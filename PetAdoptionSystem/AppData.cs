//provides shared access to the PetManager and ApplicationManager objects throughout the application.

namespace PetAdoptionSystem
{
    public static class AppData
    {

        // Creates a shared PetManager object to handle pet-related operations.
        public static PetManager PetManager = new PetManager();

        // Creates a shared ApplicationManager object to handle adoption application operations.
        public static ApplicationManager ApplicationManager = new ApplicationManager();
    }
}
