using System;
using Core;

namespace Treasure {
    public abstract class TreasureBase : Interactable {
        public static event Action<TreasureBase> TreasureInteracted;

        public abstract int GetPoints();

        protected void NotifyInteracted() {
            TreasureInteracted?.Invoke(this);
        }
    }
}