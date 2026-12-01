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
        public Cell Cell { get; set; }

        public Player Player { get; set; }

        private MeshRenderer _meshRenderer;

        private void Awake() => _meshRenderer = GetComponent<MeshRenderer>();

        public void SetCell(Cell newCell) => Cell = newCell;

        public void SetColor()
        {
            if (_meshRenderer == null)
            {
                return;
            }

            _meshRenderer.material.color = Player == Player.White ? Color.white : Color.black;
        }

        public void OnPointerEnter(PointerEventData data) { }
        public void OnPointerExit(PointerEventData data) { }
        public void OnPointerClick(PointerEventData data) { }
    }
}
