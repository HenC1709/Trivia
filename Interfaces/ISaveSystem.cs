using Trivia.Scripts.Core;

namespace Trivia.interfaces
{
    public interface ISaveSystem
    {
        // el "qué":
        void SaveUser(string path, UserProfile profile);
        UserProfile? LoadUser(string path);
    }
}