using System;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using System.Drawing;
using System.Collections.Specialized;

namespace Drawing_Reference_Randomizer
{
    public partial class Form1 : Form
    {
        private string? currentReferenceFile = null;
        private string? currentCharacterFile = null;

        private enum DisplayMode { ReferenceOnly, ReferenceAndCharacter }
        private DisplayMode currentMode = DisplayMode.ReferenceOnly;

        // Paths will be resolved at runtime
        private readonly string referenceFolder;
        private readonly string characterFolder;

        private readonly Random rand = new Random();
        private int lastRefIndex = -1;
        private int lastCharIndex = -1;

        public Form1()
        {
            InitializeComponent();

            // Build folder paths relative to the executable
            string basePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Images");
            referenceFolder = Path.Combine(basePath, "reference");
            characterFolder = Path.Combine(basePath, "character_sheet");

            // Ensure folders exist (creates them if missing)
            Directory.CreateDirectory(referenceFolder);
            Directory.CreateDirectory(characterFolder);
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnModeSwitch1_Click_1(object sender, EventArgs e)
        {
            currentMode = DisplayMode.ReferenceOnly;
            pictureBoxCharacter.Visible = false;
            MessageBox.Show("Switched to Mode 1: Reference Only");
        }

        private void btnModeSwitch2_Click_1(object sender, EventArgs e)
        {
            currentMode = DisplayMode.ReferenceAndCharacter;
            pictureBoxCharacter.Visible = true;
            MessageBox.Show("Switched to Mode 2: Reference + Character Sheet");
        }

        private void btnRandomize_Click_1(object sender, EventArgs e)
        {
            try
            {
                // --- Load Reference ---
                string[] refFiles = Directory.GetFiles(referenceFolder, "*.*")
                    .Where(f => f.EndsWith(".jpg", StringComparison.OrdinalIgnoreCase) ||
                                f.EndsWith(".png", StringComparison.OrdinalIgnoreCase))
                    .ToArray();

                if (refFiles.Length == 0)
                {
                    MessageBox.Show($"No reference images found!\n\nPlace files in:\n{referenceFolder}");
                    return;
                }

                int refIndex;
                do { refIndex = rand.Next(refFiles.Length); }
                while (refFiles.Length > 1 && refIndex == lastRefIndex);
                lastRefIndex = refIndex;

                pictureBox1.Image?.Dispose();
                currentReferenceFile = refFiles[refIndex];
                pictureBox1.Image = Image.FromFile(currentReferenceFile);

                // --- Mode 2: Load Character Sheet ---
                if (currentMode == DisplayMode.ReferenceAndCharacter)
                {
                    string[] charFiles = Directory.GetFiles(characterFolder, "*.*")
                        .Where(f => f.EndsWith(".jpg", StringComparison.OrdinalIgnoreCase) ||
                                    f.EndsWith(".png", StringComparison.OrdinalIgnoreCase) ||
                                    f.EndsWith(".webp", StringComparison.OrdinalIgnoreCase))
                        .ToArray();

                    if (charFiles.Length == 0)
                    {
                        MessageBox.Show($"No character sheet images found!\n\nPlace files in:\n{characterFolder}");
                        return;
                    }

                    int charIndex;
                    do { charIndex = rand.Next(charFiles.Length); }
                    while (charFiles.Length > 1 && charIndex == lastCharIndex);
                    lastCharIndex = charIndex;

                    pictureBoxCharacter.Image?.Dispose();
                    currentCharacterFile = charFiles[charIndex];
                    pictureBoxCharacter.Image = Image.FromFile(currentCharacterFile);
                }
                else
                {
                    currentCharacterFile = null;
                    pictureBoxCharacter.Image?.Dispose();
                }

                pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
                pictureBoxCharacter.SizeMode = PictureBoxSizeMode.Zoom;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}");
            }
        }

        private void btnCopyToClipboard_Click(object sender, EventArgs e)
        {
            try
            {
                var files = new StringCollection();
                if (!string.IsNullOrEmpty(currentReferenceFile))
                    files.Add(currentReferenceFile);
                if (!string.IsNullOrEmpty(currentCharacterFile))
                    files.Add(currentCharacterFile);

                if (files.Count > 0)
                {
                    Clipboard.SetFileDropList(files);
                    MessageBox.Show("File(s) copied to clipboard! Paste into a folder or desktop.");
                }
                else
                {
                    MessageBox.Show("No file selected to copy.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error copying file(s): {ex.Message}");
            }
        }
    }
}
