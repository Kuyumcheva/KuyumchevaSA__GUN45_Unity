using System.Collections;
using System.Collections.Generic;
using Tactics.Units;
using UnityEngine;

namespace Tactics.Controllers.Commands
{
    public interface IGameplayCommand
    {
        void Interact(Cell cell);
    }
}
