
using FirebaseAdmin;
using Google.Apis.Auth.OAuth2;

namespace Infrastructre.Config
{
    public static class FirebaseInitializer
    {
        private static bool _initialized = false;

        public static void Initialize(string jsonPath)
        {
            if (_initialized) return;

            FirebaseApp.Create(new AppOptions
            {
                Credential = GoogleCredential.FromFile(jsonPath)
            });

            _initialized = true;
        }
    }

}
