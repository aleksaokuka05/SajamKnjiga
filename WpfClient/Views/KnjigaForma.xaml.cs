
using System.Collections.Generic;
using System.Windows;
using Core.Models;
using SajamKnjiga.Controllers;
using SajamKnjiga.DTO;
using System.Linq;
using System;
namespace SajamKnjiga.Views
{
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
        }
        private void Potvrdi_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                Izdavac? izdavac = Izdavaci
                    .FirstOrDefault(i => i.Id == Knjiga.IzdavacId);

                if (izdavac == null)
                {
                    MessageBox.Show("Izaberite izdavača.");
                    return;
                }

                Knjiga novaKnjiga = new Knjiga(
                    Knjiga.ISBN,
                    Knjiga.Naziv,
                    Knjiga.Zanr,
                    Knjiga.GodinaIzdanja,
                    Knjiga.Cena,
                    Knjiga.BrojStrana,
                    izdavac
                );

                novaKnjiga.Autori = Knjiga.Autori;

                if (_izmena)
                {
                    novaKnjiga.Id = Knjiga.Id;
                    _knjigaController.Update(novaKnjiga);
                }
                else
                {
                    _knjigaController.Add(novaKnjiga);
                }

                Close();
            }
            catch (Exception ex)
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
