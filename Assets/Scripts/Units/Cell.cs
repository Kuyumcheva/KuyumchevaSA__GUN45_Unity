using System.Collections;
using System.Collections.Generic;
using Tactics.Controllers.Commands;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Tactics.Units
{
    public class Cell : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler
    {
        [Header("Базовые цвета клеток")]
        [SerializeField] private Color _blackCellColor = new Color(0.25f, 0.25f, 0.25f);
        [SerializeField] private Color _whiteCellColor = new Color(0.85f, 0.85f, 0.85f);

        [Header("Цвета состояний")]
        [SerializeField] private Color _hoverColor;
        [SerializeField] private Color _selectedColor;
        [SerializeField] private Color _targetColor;
        [SerializeField] private Color _moveColor;
        [SerializeField] private Color _forcedColor;

        public int X { get; set; }
        public int Y { get; set; }
        public bool IsBlack { get; set; }
        public Unit Unit { get; set; }
        public IGameplayCommand ClickCommand { get; set; }

        private MeshRenderer _meshRenderer;
        private Material _cellMaterial;
        private bool _isSelected;
        private bool _isTarget;
        private bool _isForced;
        private bool _isHighlighted;
        private bool _isHovered;

        private void Awake()
        {
            _meshRenderer = GetComponent<MeshRenderer>();
            _cellMaterial = _meshRenderer.material;

            RefreshColor();
        }

        public void SetUnit(Unit unit)
        {
            Unit = unit;
        }

        public void ClearUnit()
        {
            Unit = null;
        }

        public void RefreshColor()
        {
            if (_cellMaterial == null)
            {
                return;
            }

            _cellMaterial.color = IsBlack ? _blackCellColor : _whiteCellColor;
        }

        public void SetSelected(bool value)
        {
            _isSelected = value;
            RefreshStateColor();
        }

        public void SetTarget(bool value)
        {
            _isTarget = value;
            RefreshStateColor();
        }

        public void SetHighlighted(bool value)
        {
            _isHighlighted = value;
            RefreshStateColor();
        }

        public void SetForced(bool value)
        {
            _isForced = value;
            RefreshStateColor();
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            _isHovered = true;
            RefreshStateColor();
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            _isHovered = false;
            RefreshStateColor();
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            if (eventData.button != PointerEventData.InputButton.Left)
            {
                return;
            }

            ClickCommand?.Interact(this);
        }

        private void RefreshStateColor()
        {
            if (_cellMaterial == null)
            {
                return;
            }

            if (_isSelected)
            {
                _cellMaterial.color = _selectedColor;
            }
            else if (_isTarget)
            {
                _cellMaterial.color = _targetColor;
            }
            else if (_isForced)
            {
                _cellMaterial.color = _forcedColor;
            }
            else if (_isHighlighted)
            {
                _cellMaterial.color = _moveColor;
            }
            else if (_isHovered)
            {
                _cellMaterial.color = _hoverColor;
            }
            else
            {
                RefreshColor();
            }
        }
    }
}
