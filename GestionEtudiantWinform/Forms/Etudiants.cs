using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using GestionEtudiantWinform.Models;
using GestionEtudiantWinform.Services;

namespace GestionEtudiantWinform
{
    public partial class Etudiants : Form
    {
        private readonly ApiService apiService;
        private int selectedEtudiantId = 0;

        public Etudiants()
        {
            InitializeComponent();
            apiService = new ApiService();
        }

        private async void Etudiants_Load(object sender, EventArgs e)
        {
            await ChargerEtudiants();
        }

        private async Task ChargerEtudiants()
        {
            try
            {
                var etudiants = await apiService.ChargerEtudiants();
                dataGridView.DataSource = etudiants;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur: {ex.Message}", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnAjouter_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNom.Text) || 
                string.IsNullOrWhiteSpace(txtPrenom.Text) || 
                string.IsNullOrWhiteSpace(txtEmail.Text))
            {
                MessageBox.Show("Veuillez remplir tous les champs.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var etudiant = new Etudiant
                {
                    Nom = txtNom.Text,
                    Prenom = txtPrenom.Text,
                    Email = txtEmail.Text
                };

                await apiService.AjouterEtudiant(etudiant);
                MessageBox.Show("Étudiant ajouté avec succès!", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ViderChamps();
                await ChargerEtudiants();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur: {ex.Message}", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnModifier_Click(object sender, EventArgs e)
        {
            if (selectedEtudiantId == 0)
            {
                MessageBox.Show("Veuillez sélectionner un étudiant à modifier.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtNom.Text) || 
                string.IsNullOrWhiteSpace(txtPrenom.Text) || 
                string.IsNullOrWhiteSpace(txtEmail.Text))
            {
                MessageBox.Show("Veuillez remplir tous les champs.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var etudiant = new Etudiant
                {
                    Id = selectedEtudiantId,
                    Nom = txtNom.Text,
                    Prenom = txtPrenom.Text,
                    Email = txtEmail.Text
                };

                await apiService.ModifierEtudiant(selectedEtudiantId, etudiant);
                MessageBox.Show("Étudiant modifié avec succès!", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ViderChamps();
                selectedEtudiantId = 0;
                await ChargerEtudiants();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur: {ex.Message}", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnSupprimer_Click(object sender, EventArgs e)
        {
            if (selectedEtudiantId == 0)
            {
                MessageBox.Show("Veuillez sélectionner un étudiant à supprimer.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var result = MessageBox.Show("Êtes-vous sûr de vouloir supprimer cet étudiant?", 
                "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                try
                {
                    await apiService.SupprimerEtudiant(selectedEtudiantId);
                    MessageBox.Show("Étudiant supprimé avec succès!", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ViderChamps();
                    selectedEtudiantId = 0;
                    await ChargerEtudiants();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Erreur: {ex.Message}", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void dataGridView_SelectionChanged(object sender, EventArgs e)
        {
            if (dataGridView.SelectedRows.Count > 0)
            {
                var row = dataGridView.SelectedRows[0];
                selectedEtudiantId = Convert.ToInt32(row.Cells["Id"].Value);
                txtNom.Text = row.Cells["Nom"].Value.ToString();
                txtPrenom.Text = row.Cells["Prenom"].Value.ToString();
                txtEmail.Text = row.Cells["Email"].Value.ToString();
            }
        }

        private void ViderChamps()
        {
            txtNom.Clear();
            txtPrenom.Clear();
            txtEmail.Clear();
            selectedEtudiantId = 0;
        }

        private async void btnQuitter_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show(
                "Voulez-vous arrêter l'API en quittant l'application?", 
                "Quitter", 
                MessageBoxButtons.YesNoCancel, 
                MessageBoxIcon.Question);

            if (result == DialogResult.Cancel)
            {
                return;
            }

            if (result == DialogResult.Yes)
            {
                try
                {
                    await apiService.ArreterApi();
                    await Task.Delay(500);
                }
                catch
                {
                }
            }

            Application.Exit();
        }
    }
}

