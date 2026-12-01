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

        [Header("Базовые цвета клеток")]
        [SerializeField] private Color _blackCellColor = Color.black;
        [SerializeField] private Color _whiteCellColor = new Color(0.85f, 0.85f, 0.85f);

        [Header("Цвета состояний")]
        [SerializeField] private Color _hoverColor;
        [SerializeField] private Color _selectedColor;
        [SerializeField] private Color _targetColor;
        [SerializeField] private Color _moveColor;
        [SerializeField] private Color _forcedColor;

        private MeshRenderer _meshRenderer;
        private bool _isSelected;
        private bool _isForced;

        private void Awake()
        {
            _meshRenderer = GetComponent<MeshRenderer>();
        }

        public void SetUnit(Unit newUnit)
        {
            Unit = newUnit;

            if (Unit != null)
            {
                Unit.Cell = this;
            }

            RefreshColor();
        }

        public void ClearUnit()
        {
            Unit = null;
        }

        public void SetSelected(bool selected)
        {
            _isSelected = selected;
            RefreshColor();
        }

        public void SetForced(bool forced)
        {
            _isForced = forced;
            RefreshColor();
        }

        public void RefreshColor()
        {
            if (_meshRenderer == null)
            {
                return;
            }

            if (_isForced)
            {
                _meshRenderer.material.color = _forcedColor;
            }
            else if (_isSelected)
            {
                _meshRenderer.material.color = _selectedColor;
            }
            else
            {
                _meshRenderer.material.color = IsBlack ? _blackCellColor : _whiteCellColor;
            }
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            if (_meshRenderer == null)
            {
                return;
            }

            _meshRenderer.material.color = _hoverColor;
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            RefreshColor();
        }

        public void OnPointerClick(PointerEventData eventData)
        {

        }
    }
}
