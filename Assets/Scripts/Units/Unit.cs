using System.Collections;
using System.Collections.Generic;
using Tactics.Units;
using Primitives;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Tactics.Units
{
    public class Unit : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler
    {
        public Player Player { get; set; }
        public Cell Cell { get; set; }
        public UnitType Type { get; set; }
        public int ForwardDirection { get; set; }

        private MeshRenderer _meshRenderer;
        private Material _unitMaterial;
        private Cell _highlightedCell;

        private void Awake()
        {
            _meshRenderer = GetComponent<MeshRenderer>();
            _unitMaterial = _meshRenderer.material;
        }

        public void SetCell(Cell newCell)
        {
            Cell = newCell;
        }

        public void SetColor()
        {
            if (_unitMaterial == null)
            {
                return;
            }

            _unitMaterial.color = Player == Player.White ? Color.white : Color.black;
        }

        public void Promote()
        {
            Type = UnitType.King;
            _unitMaterial.color = Player == Player.White
                ? Color.red
                : new Color(0.35f, 0.6f, 0.9f);
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            if (Cell != null && Cell != _highlightedCell)
            {
                Cell.OnPointerEnter(eventData);
                _highlightedCell = Cell;
            }
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            if (_highlightedCell != null)
            {
                _highlightedCell.OnPointerExit(eventData);
                _highlightedCell = null;
            }
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            if (Cell != null)
            {
                Cell.OnPointerClick(eventData);
            }
        }
    }
}
