using UnityEngine;


namespace Chess
{
    [CreateAssetMenu(
        fileName = "PieceSpriteSet",
        menuName = "Chess/PieceSpriteSet",
        order = 0)]
    public class PieceSpriteSet : ScriptableObject
    {
        public Sprite whitePawn;
        public Sprite blackPawn;
        public Sprite whiteKnight;
        public Sprite blackKnight;
        public Sprite whiteBishop;
        public Sprite blackBishop;
        public Sprite whiteRook;
        public Sprite blackRook;
        public Sprite whiteQueen;
        public Sprite blackQueen;
        public Sprite whiteKing;
        public Sprite blackKing;

        public Sprite GetSprite(PieceType type, PlayerSide side)
        {
            bool w = side == PlayerSide.White;
            return type switch
            {
                PieceType.Pawn   => w ? whitePawn   : blackPawn,
                PieceType.Knight => w ? whiteKnight : blackKnight,
                PieceType.Bishop => w ? whiteBishop : blackBishop,
                PieceType.Rook   => w ? whiteRook   : blackRook,
                PieceType.Queen  => w ? whiteQueen  : blackQueen,
                PieceType.King   => w ? whiteKing   : blackKing,
                _ => null
            };
        }
    }
}