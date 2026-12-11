using UnityEditor;
using UnityEngine;

namespace TankGame.Input.Editor
{
    /// <summary>
    /// 戦車の実装前でも、現在の入力をInspectorで確認できるようにする。
    /// </summary>
    [CustomEditor(typeof(GameInputReader))]
    public sealed class GameInputReaderEditor : UnityEditor.Editor
    {
        /// <summary>
        /// 設定アセットと、実行中の入力値を表示する。
        /// </summary>
        public override void OnInspectorGUI()
        {
            DrawDefaultInspector();
            if (!Application.isPlaying)
            {
                return;
            }

            // 表示対象の入力担当。
            var input = (GameInputReader)target;
            EditorGUILayout.Space();
            EditorGUILayout.LabelField("実行中の入力", EditorStyles.boldLabel);
            using (new EditorGUI.DisabledScope(true))
            {
                EditorGUILayout.Toggle("ゲーム入力の受付", input.GameplayEnabled);
                EditorGUILayout.Vector2Field("移動入力", input.MoveInput);
                EditorGUILayout.Vector2Field("マウスの画面座標", input.AimScreenPosition);
                EditorGUILayout.Toggle("発射を押している", input.IsFireHeld);
                EditorGUILayout.EnumPopup("弾の選択", input.SelectedProjectile);
            }
        }

        /// <summary>
        /// 再生中だけ表示を更新する。ゲームの更新処理は追加しない。
        /// </summary>
        public override bool RequiresConstantRepaint()
        {
            return Application.isPlaying;
        }
    }
}
