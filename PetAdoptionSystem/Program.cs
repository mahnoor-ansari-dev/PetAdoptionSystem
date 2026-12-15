namespace PetAdoptionSystem //to organise related classes and prevent naming conflicts between classes with the same name.
{

    // The Program class contains the starting point of our application.
    internal static class Program
    {

        [STAThread] //Marked with the STAThread attribute, which is necessary for Windows Forms applications to ensure that the UI components are accessed from a single thread.

        
        // It is marked as static, so we don't need to create an object of Program to execute it.
        static void Main() // The main method is the entry point of the application.
        {

            // To customize application configuration such as set high DPI settings or default font,
            // Initializes the default application settings, including DPI and fonts.
            ApplicationConfiguration.Initialize();


            // The application continues running until the form is closed.
            Application.Run(new WelcomeLoginForm());

        }
    }
}