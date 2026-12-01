using System.Collections;
using System.Collections.Generic;
using Tactics.Controllers.Commands;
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
        public IGameplayCommand ClickCommand { get; set; }

        [Header("Цвета клетки")]
        [SerializeField] private Color _blackCellColor = Color.black;
        [SerializeField] private Color _whiteCellColor = new Color(0.95f, 0.95f, 0.95f);
        [SerializeField] private Color _hoverColor = new Color(0.35f, 0.6f, 0.9f);
        [SerializeField] private Color _selectedColor = new Color(0.2f, 0.45f, 0.8f);
        [SerializeField] private Color _highlightedColor = new Color(0.3f, 0.85f, 0.4f);
        [SerializeField] private Color _forcedColor = new Color(0.9f, 0.8f, 0.1f);

        private MeshRenderer _meshRenderer;
        private bool _isSelected;
        private bool _isHighlighted;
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

        public void SetHighlighted(bool highlighted)
        {
            _isHighlighted = highlighted;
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
            else if (_isHighlighted)
            {
                _meshRenderer.material.color = _highlightedColor;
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
            if (ClickCommand != null)
            {
                ClickCommand.Interact(this);
            }
        }
    }
}
