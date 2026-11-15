namespace Member.KYM.Scripts.CoreSystem.DataSystem.SaveSystem
{
    public interface ISaveable
    {
        SaveIdDataSO SaveId { get; }
        string GetSaveData();
        void RestoreData(string data);
    }
}