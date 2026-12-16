using Square.Puzzle;

namespace Square.Coast
{
    // The book outlives editor screens and test sessions, including each slot's history.
    public sealed class WorkshopBook
    {
        public const int Count = 6;
        readonly WorkshopDraft[] boards = new WorkshopDraft[Count];
        public int Active { get; private set; } = Progress.DraftSlot;
        public int Brush { get; set; } = 1;
        public WorkshopDraft Current => boards[Active];
        public WorkshopDraft this[int slot] => boards[slot];

        public WorkshopBook()
        {
            for (int i = 0; i < Count; i++)
            {
                int slot = i;
                boards[slot] = new WorkshopDraft(Progress.LoadDraft(slot));
                boards[slot].Changed += layout => Progress.SaveDraft(slot, layout);
            }
        }

        public void Select(int slot)
        {
            Active = slot;
            Progress.DraftSlot = slot;
        }
    }
}
