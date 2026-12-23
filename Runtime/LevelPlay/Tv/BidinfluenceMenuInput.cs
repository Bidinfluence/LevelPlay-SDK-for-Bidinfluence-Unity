namespace BidinfluenceSDK.Mediation
{
    /// <summary>
    /// Select is never Back. Escape and the Cancel action are Back / Menu.
    /// </summary>
    public static class BidinfluenceMenuInput
    {
        public readonly struct Sample
        {
            public readonly bool Escape;
            public readonly bool Cancel;
            public readonly bool Select;

            public Sample(bool escape, bool cancel, bool select)
            {
                Escape = escape;
                Cancel = cancel;
                Select = select;
            }
        }

        public static bool IsBack(Sample sample)
        {
            if (sample.Select && !sample.Escape && !sample.Cancel)
                return false;
            return sample.Escape || sample.Cancel;
        }
    }
}
