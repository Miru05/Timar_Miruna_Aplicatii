using System;
using System.IO;
using Microsoft.Maui;
using Microsoft.Maui.Controls;
using TimarMirunaLab7.Data;

namespace TimarMirunaLab7
{
    public partial class App : Application
    {
        // instanța bazei de date
        private static ShoppingListDatabase database;

        public static ShoppingListDatabase Database
        {
            get
            {
                if (database == null)
                {
                    database = new ShoppingListDatabase(
                        Path.Combine(
                            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                            "ShoppingList.db3"));
                }
                return database;
            }
        }

        public App()
        {
            InitializeComponent();
            MainPage = new AppShell();
        }
    }
}
