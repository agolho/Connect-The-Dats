using System;
using System.Collections;
using System.Collections.Generic;
using ConnectTheDats.Audio;
using ConnectTheDats.Core;
using ConnectTheDats.Theming;
using ConnectTheDats.UI;
using ConnectTheDats.View;
using UnityEngine;
using Random = System.Random;

namespace ConnectTheDats.Game
{
    /// <summary>
    /// Runs the game: owns the <see cref="Board"/> and the chain being drawn, reacts to the input
    /// controller and the UI, and tells the views what changed. Everything is wired in the inspector;
    /// there are no singletons.
    /// </summary>
    public sealed class GameController : MonoBehaviour
    {
        private const string SaveKey = "GridData";

        private enum State
        {
            Idle,
            Drawing,
            Resolving,
        }

        [Serializable]
        private class SaveData
        {
            public int rows;
            public int cols;
            public int[] cellValues;
        }

        [Header("Board")]
        [SerializeField, Min(2)] private int rows = 5;
        [SerializeField, Min(2)] private int cols = 5;
        [Tooltip("Distance between dot centres, in board units.")]
        [SerializeField] private float spacing = 1.6f;
        [Tooltip("Weight i is the chance of a new dot being 2^(i+1). Weights do not need to add up to 1.")]
        [SerializeField] private float[] spawnWeights = { 0.1f, 0.224f, 0.3f, 0.175f, 0.125f, 0.05f, 0.025f, 0.001f };

        [Header("Scene")]
        [SerializeField] private GridInputController input;
        [SerializeField] private BoardView boardView;
        [SerializeField] private LineView lineView;
        [SerializeField] private LineIndicator lineIndicator;
        [SerializeField] private ThemeService themes;
        [SerializeField] private SoundManager sound;
        [SerializeField] private UIManager ui;

        private readonly Random _random = new Random();
        private readonly LinePath _path = new LinePath();
        private Board _board;
        private BoardLayout _layout;
        private SpawnTable _spawnTable;
        private State _state = State.Idle;

        private void Awake()
        {
            Application.targetFrameRate = 120;
        }

        private void Start()
        {
            _spawnTable = new SpawnTable(spawnWeights);
            _layout = new BoardLayout(boardView.DotRoot, rows, cols, spacing);

            input.Initialise(_layout);
            input.Pressed += OnPressed;
            input.DraggedOver += OnDraggedOver;
            input.Released += OnReleased;

            ui.ResetConfirmed += ResetGame;
            ui.ShuffleRequested += Shuffle;
            ui.ThemeRequested += themes.Next;
            ui.ModalChanged += OnModalChanged;
            themes.Changed += OnThemeChanged;

            lineIndicator.Hide();
            StartGame(LoadOrCreateBoard());
        }

        private void OnDestroy()
        {
            if (input != null)
            {
                input.Pressed -= OnPressed;
                input.DraggedOver -= OnDraggedOver;
                input.Released -= OnReleased;
            }
            if (ui != null)
            {
                ui.ResetConfirmed -= ResetGame;
                ui.ShuffleRequested -= Shuffle;
                ui.ModalChanged -= OnModalChanged;
                if (themes != null) ui.ThemeRequested -= themes.Next;
            }
            if (themes != null) themes.Changed -= OnThemeChanged;
        }

        private void StartGame(Board board)
        {
            StopAllCoroutines();
            _board = board;
            _path.Clear();
            lineView.Clear();
            lineIndicator.Hide();
            boardView.Build(_board, _layout, themes.Current);
            _state = State.Idle;
            Save();
            RefreshShuffleButton();
        }

        #region Input

        private void OnPressed(GridCoord cell)
        {
            if (_state != State.Idle || !_path.Begin(_board, cell)) return;

            _state = State.Drawing;
            boardView.SetHighlighted(_board, cell, true);
            sound.PlayConnect(_path.Count);
            UpdateIndicator();
        }

        private void OnDraggedOver(GridCoord cell)
        {
            if (_state != State.Drawing) return;

            var previousLast = _path.Last;
            switch (_path.TryExtend(_board, cell, out var removed))
            {
                case ExtendResult.Added:
                    lineView.Push(_layout.WorldPosition(previousLast), _layout.WorldPosition(cell), themes.Current.GetColor(_path.Value));
                    boardView.SetHighlighted(_board, cell, true);
                    break;
                case ExtendResult.Backtracked:
                    lineView.Pop();
                    boardView.SetHighlighted(_board, removed, false);
                    break;
                default:
                    return;
            }

            sound.PlayConnect(_path.Count);
            UpdateIndicator();
        }

        private void OnReleased()
        {
            if (_state != State.Drawing) return;

            if (_path.Count > 1)
            {
                StartCoroutine(ResolveMerge());
                return;
            }

            foreach (var cell in _path.Cells) boardView.SetHighlighted(_board, cell, false);
            EndChain();
            _state = State.Idle;
        }

        private void OnModalChanged(bool open) => input.InputEnabled = !open;

        #endregion

        #region Turn resolution

        private IEnumerator ResolveMerge()
        {
            _state = State.Resolving;

            var chain = new List<GridCoord>(_path.Cells);
            var result = _path.ResultValue;
            EndChain();

            _board.ApplyMerge(chain, result);
            sound.PlayMerge();
            yield return boardView.AnimateMerge(_board, chain, result);

            var moves = _board.ApplyGravity();
            yield return boardView.AnimateGravity(_board, moves);

            var spawns = _board.FillEmpty(_spawnTable, _random);
            yield return boardView.AnimateSpawns(_board, spawns);

            Save();
            RefreshShuffleButton();
            _state = State.Idle;
        }

        private void EndChain()
        {
            _path.Clear();
            lineView.Clear();
            lineIndicator.Hide();
        }

        private void UpdateIndicator() => lineIndicator.Show(_path.ResultValue, themes.Current);

        #endregion

        #region Commands

        private void Shuffle()
        {
            if (_state != State.Idle) return;
            StartCoroutine(ShuffleRoutine());
        }

        private IEnumerator ShuffleRoutine()
        {
            _state = State.Resolving;
            ui.SetShuffleVisible(false);

            _board.Shuffle(_random);
            yield return boardView.AnimateShuffle(_board);

            Save();
            RefreshShuffleButton();
            _state = State.Idle;
        }

        private void ResetGame()
        {
            PlayerPrefs.DeleteKey(SaveKey);
            StartGame(CreateBoard());
        }

        private void OnThemeChanged(ThemeData theme)
        {
            boardView.SetTheme(theme);
            if (_state == State.Drawing)
            {
                // Recolour the line in progress by redrawing it.
                lineView.Clear();
                for (var i = 1; i < _path.Count; i++)
                    lineView.Push(_layout.WorldPosition(_path.Cells[i - 1]), _layout.WorldPosition(_path.Cells[i]), theme.GetColor(_path.Value));
                UpdateIndicator();
            }
        }

        private void RefreshShuffleButton() => ui.SetShuffleVisible(!_board.HasAnyMove());

        #endregion

        #region Save and load

        private Board CreateBoard()
        {
            var board = new Board(rows, cols);
            board.FillEmpty(_spawnTable, _random);
            return board;
        }

        private Board LoadOrCreateBoard()
        {
            var json = PlayerPrefs.GetString(SaveKey, string.Empty);
            if (string.IsNullOrEmpty(json)) return CreateBoard();

            try
            {
                var data = JsonUtility.FromJson<SaveData>(json);
                var board = new Board(rows, cols);
                // Saves from another board size, or from the old version of the game, start a fresh board.
                if (data != null && data.rows == rows && data.cols == cols && board.TryLoad(data.cellValues))
                {
                    board.FillEmpty(_spawnTable, _random);
                    return board;
                }
            }
            catch (ArgumentException)
            {
                // Corrupt JSON: fall through to a new board.
            }

            Debug.LogWarning("Saved board did not match this board; starting a new one.");
            return CreateBoard();
        }

        private void Save()
        {
            var data = new SaveData { rows = rows, cols = cols, cellValues = _board.ToArray() };
            PlayerPrefs.SetString(SaveKey, JsonUtility.ToJson(data));
            PlayerPrefs.Save();
        }

        #endregion
    }
}
