using CommunityToolkit.Mvvm.Messaging;

namespace SinsIIModListManager
{
    public static class Utils
    {
        /// <summary>
        /// Where to move selected target.
        /// </summary>
        public enum MoveTarget
        {
            Up,
            Down,
            Preset,
            Active
        }

        /// <summary>
        /// Source.
        /// </summary>
        public enum Source
        {
            Active,
            Available,
            Preset
        }

        /// <summary>
        /// Type of data required from selection.
        /// </summary>
        public enum SelectionDataType
        {
            Index,
            Count,
            ItemsList
        }

        /// <summary>
        /// Messenger that allows communication between viewmodels.
        /// </summary>
        public static WeakReferenceMessenger CrossViewmodelMessenger { get; } = new();

        /// <summary>
        /// Moves an item of a <see cref="List{T}"/> up by one.
        /// </summary>
        /// <typeparam name="T">Item type.</typeparam>
        /// <param name="list">List where the item is.</param>
        /// <param name="index">Item index.</param>
        public static void MoveUp<T>(this List<T> list, int index)
        {
            T item = list[index];
            if (index > -1)
            {
                list.RemoveAt(index);
                list.Insert(index - 1, item);
            }
        }

        /// <summary>
        /// Moves an item of a <see cref="List{T}"/> down by one.
        /// </summary>
        /// <typeparam name="T">Item type.</typeparam>
        /// <param name="list">List where the item is.</param>
        /// <param name="index">Item index.</param>
        public static void MoveDown<T>(this List<T> list, int index)
        {
            T item = list[index];
            if (index > -1)
            {
                list.RemoveAt(index);
                list.Insert(index + 1, item);
            }
        }
    }
}