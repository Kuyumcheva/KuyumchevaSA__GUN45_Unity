using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Tactics.Units
{
    public class Cell : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler
    {
        public int X { get; set; }
        public int Y { get; set; }
        public bool IsBlack { get; set; }
        public Unit Unit { get; set; }

        [SerializeField] private Color _blackCellColor = Color.black;
        [SerializeField] private Color _whiteCellColor = new Color(0.95f, 0.95f, 0.95f);

        private MeshRenderer _meshRenderer;

        private void Awake() => _meshRenderer = GetComponent<MeshRenderer>();

        public void SetUnit(Unit newUnit)
        {
            Unit = newUnit;

            if (Unit != null)
            {
                Unit.Cell = this;
            }

            SetColor();
        }

        public void Clear() => Unit = null;

        public void SetColor()
        {
            if (_meshRenderer == null)
            {
                return;
            }

            _meshRenderer.material.color = IsBlack ? _blackCellColor : _whiteCellColor;
        }

        public void OnPointerClick(PointerEventData data) { }
        public void OnPointerEnter(PointerEventData data) { }
        public void OnPointerExit(PointerEventData data) { }
    }
}
