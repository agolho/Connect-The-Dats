using UnityEngine;
using UnityEngine.UI;

namespace ConnectTheDats.View
{
    /// <summary>One straight piece of the drawn line, stretched between two dot centres.</summary>
    public sealed class LineSegment : MonoBehaviour
    {
        [SerializeField] private Image image;

        public void Place(Vector3 localFrom, Vector3 localTo, Color color)
        {
            var rect = (RectTransform)transform;
            var delta = localTo - localFrom;

            rect.localPosition = (localFrom + localTo) * 0.5f;
            rect.localRotation = Quaternion.FromToRotation(Vector3.right, delta);
            rect.sizeDelta = new Vector2(delta.magnitude, rect.sizeDelta.y);
            image.color = color;
        }
    }
}
