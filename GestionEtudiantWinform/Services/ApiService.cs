using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using GestionEtudiantWinform.Models;

namespace GestionEtudiantWinform.Services
{
    public class ApiService
    {
        private readonly HttpClient client;
        private readonly string url = "https://localhost:7242/api/etudiants";

        public ApiService()
        {
            client = new HttpClient();
            client.BaseAddress = new Uri(url);
        }

        public async Task<List<Etudiant>> ChargerEtudiants()
        {
            try
            {
                var response = await client.GetAsync("");
                var content = await response.Content.ReadAsStringAsync();
                return JsonConvert.DeserializeObject<List<Etudiant>>(content);
            }
            catch (Exception ex)
            {
                throw new Exception($"Erreur lors de la récupération des étudiants: {ex.Message}");
            }
        }

        public async Task<Etudiant> GetEtudiant(int id)
        {
            try
            {
                var response = await client.GetAsync($"{id}");
                var content = await response.Content.ReadAsStringAsync();
                return JsonConvert.DeserializeObject<Etudiant>(content);
            }
            catch (Exception ex)
            {
                throw new Exception($"Erreur lors de la récupération de l'étudiant: {ex.Message}");
            }
        }

        public async Task<Etudiant> AjouterEtudiant(Etudiant etudiant)
        {
            try
            {
                var json = JsonConvert.SerializeObject(etudiant);
                var content = new StringContent(
                    json, 
                    Encoding.UTF8, 
                    "application/json"
                );
                var response = await client.PostAsync("", content);
                var responseContent = await response.Content.ReadAsStringAsync();
                return JsonConvert.DeserializeObject<Etudiant>(responseContent);
            }
            catch (Exception ex)
            {
                throw new Exception($"Erreur lors de l'ajout de l'étudiant: {ex.Message}");
            }
        }

        public async Task ModifierEtudiant(int id, Etudiant etudiant)
        {
            try
            {
                var json = JsonConvert.SerializeObject(etudiant);
                var content = new StringContent(
                    json, 
                    Encoding.UTF8, 
                    "application/json"
                );
                var response = await client.PutAsync($"{id}", content);
            }
            catch (Exception ex)
            {
                throw new Exception($"Erreur lors de la modification de l'étudiant: {ex.Message}");
            }
        }

        public async Task SupprimerEtudiant(int id)
        {
            try
            {
                var response = await client.DeleteAsync($"{id}");
            }
            catch (Exception ex)
            {
                throw new Exception($"Erreur lors de la suppression de l'étudiant: {ex.Message}");
            }
        }

        public async Task ArreterApi()
        {
            try
            {
                var shutdownUrl = "https://localhost:7242/api/shutdown";
                var httpClient = new HttpClient();
                httpClient.Timeout = TimeSpan.FromSeconds(2);
                await httpClient.PostAsync(shutdownUrl, null);
            }
            catch
            {
            }
        }
    }
}
