using UnityEngine;
using UnityEngine.EventSystems;
using Square.Puzzle;

namespace Square.Coast
{
    public class SwipeArea : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
    {
        public System.Action<Direction> Swipe;
        int? pointer;
        Vector2 origin;

        public void OnPointerDown(PointerEventData e)
        {
            if (pointer.HasValue || e.button != PointerEventData.InputButton.Left) return;
            pointer = e.pointerId;
            origin = e.position;
        }

        public void OnPointerUp(PointerEventData e)
        {
            if (pointer != e.pointerId) return;
            pointer = null;
            Vector2 delta = e.position - origin;
            if (delta.magnitude < Mathf.Min(Screen.width, Screen.height)*.045f) return;
            Swipe(Mathf.Abs(delta.x) > Mathf.Abs(delta.y)
                ? (delta.x > 0 ? Direction.Right : Direction.Left)
                : (delta.y > 0 ? Direction.Up : Direction.Down));
        }
    }
}
