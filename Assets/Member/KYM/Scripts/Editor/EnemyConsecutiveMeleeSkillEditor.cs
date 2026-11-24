using Member.KYM.Scripts.Enemies.EnemySkills;
using UnityEditor;

namespace Member.KYM.Scripts.Editor
{
    [CustomEditor(typeof(EnemyConsecutiveMeleeSkill))]
    public class EnemyConsecutiveMeleeSkillEditor : UnityEditor.Editor
    {
        public override void OnInspectorGUI()
        {
            serializedObject.Update();
            DrawPropertiesExcluding(serializedObject, "attackAnimParams");
            serializedObject.ApplyModifiedProperties();
        }
    }
}
