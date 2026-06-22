public interface ISaveSystem
{
    void SaveUser(UserProfile profile);
    UserProfile? LoadUser();
}