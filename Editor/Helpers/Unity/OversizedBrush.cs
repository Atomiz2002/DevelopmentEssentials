#if DEVELOPMENT_ESSENTIALS_EDITOR_TILEMAPS
using UnityEngine;
using UnityEditor.Tilemaps;

namespace DevelopmentEssentials.Editor.Helpers.Unity {

    [CreateAssetMenu]
    [CustomGridBrush(false, false, false, "Oversized Brush")]
    public class OversizedBrush : GridBrush {

        public Vector2Int dimensions = Vector2Int.one;

        private void OnValidate() => dimensions = Vector2Int.Max(Vector2Int.one, dimensions);

        public override void Paint(GridLayout grid, GameObject brushTarget, Vector3Int position) {
            Vector2Int d = Vector2Int.Max(Vector2Int.one, dimensions);

            // floor-snap (plain % rounds negative cells towards zero -> wrong cell left/below the origin)
            Vector3Int snappedPos = new(
                Mathf.FloorToInt((float) position.x / d.x) * d.x,
                Mathf.FloorToInt((float) position.y / d.y) * d.y,
                position.z
            );

            base.Paint(grid, brushTarget, snappedPos);
        }

    }

}
#endif