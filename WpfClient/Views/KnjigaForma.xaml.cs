
using System.Collections.Generic;
using System.Windows;
using Core.Models;
using SajamKnjiga.Controllers;
using SajamKnjiga.DTO;
using System.Linq;
using System;
namespace SajamKnjiga.Views
{
    // Izvor: OISISI, Vezbe 8, ValidationExample (AddVehicle)
    public partial class KnjigaForma : Window
    {
        private readonly KnjigaController _knjigaController;
        private bool _izmena;

        public KnjigaDTO Knjiga { get; set; }

        public List<Izdavac> Izdavaci { get; set; }
        public List<Autor> Autori { get; set; }

        private void ListaAutora_SelectionChanged(
        object sender,
        System.Windows.Controls.SelectionChangedEventArgs e)
        {
            Knjiga.Autori = ListaAutora.SelectedItems
                .Cast<Autor>()
                .ToList();
        }
        public KnjigaForma(KnjigaController knjigaController)
            : this(knjigaController, null)
        {
        }

        public KnjigaForma(KnjigaController knjigaController, KnjigaDTO? knjiga)
        {
            InitializeComponent();

            _knjigaController = knjigaController;

            _izmena = knjiga != null;
            Knjiga = knjiga ?? new KnjigaDTO();

            Izdavaci = _knjigaController.GetAllIzdavaci();
            Autori = _knjigaController.GetAllAutori();

            DataContext = this;

            if (_izmena)
            {
                Title = "Izmena knjige";
                OznaciAutoreKnjige();
            }
        }

        //kod izmene u listi se unapred oznace autori koje knjiga vec ima
        private void OznaciAutoreKnjige()
        {
            List<Autor> autoriKnjige = _knjigaController.GetAutoriKnjige(Knjiga.Id);

            foreach (Autor autor in Autori)
            {
                if (autoriKnjige.Exists(a => a.Id == autor.Id))
                {
                    ListaAutora.SelectedItems.Add(autor);
                }
            }
        }
        private void Potvrdi_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                
                if (_izmena)
                {
                    _knjigaController.Update(Knjiga.ToKnjiga());
                }
                else
                {
                    _knjigaController.Add(Knjiga.ToKnjiga());
                }

                Close();
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void Odustani_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
