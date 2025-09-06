namespace Chess
{
    public struct PieceState
    {
        public PieceType Type;
        public PlayerSide Side;
        public bool HasMoved;

        public static PieceState Empty => new PieceState { Type = PieceType.None };
        public bool IsEmpty => Type == PieceType.None;
    }
}