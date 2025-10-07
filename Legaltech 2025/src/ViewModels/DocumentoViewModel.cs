using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Windows.Input;
using Legaltech2025.Models;
using Microsoft.Win32;

namespace Legaltech2025.ViewModels
{
    public class DocumentoViewModel : BaseViewModel
    {
        private Causa _selectedCausa;
        public Causa SelectedCausa
        {
            get => _selectedCausa;
            set
            {
                _selectedCausa = value;
                OnPropertyChanged();
                UpdateDocumentos();
            }
        }

        public ObservableCollection<Causa> AllCausas { get; }
        public ObservableCollection<Documento> Documentos { get; } = new ObservableCollection<Documento>();

        public ICommand ImportarDocumentoCommand { get; }
        public ICommand ExportarDocumentoCommand { get; }
        public ICommand EliminarDocumentoCommand { get; }

        public DocumentoViewModel(IEnumerable<Cliente> clientes)
        {
            AllCausas = new ObservableCollection<Causa>(clientes.SelectMany(c => c.Causas).OrderBy(c => c.Caratula));

            ImportarDocumentoCommand = new RelayCommand(ImportarDocumento, (o) => SelectedCausa != null);
            ExportarDocumentoCommand = new RelayCommand(ExportarDocumento, CanExportOrDelete);
            EliminarDocumentoCommand = new RelayCommand(EliminarDocumento, CanExportOrDelete);

            if (AllCausas.Any())
            {
                SelectedCausa = AllCausas.First();
            }
        }

        private void UpdateDocumentos()
        {
            Documentos.Clear();
            if (SelectedCausa?.Documentos != null)
            {
                foreach (var doc in SelectedCausa.Documentos)
                {
                    Documentos.Add(doc);
                }
            }
        }

        private void ImportarDocumento(object obj)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog
            {
                Filter = "Todos los archivos (*.*)|*.*|Documentos PDF (*.pdf)|*.pdf|Documentos de Word (*.docx)|*.docx",
                Multiselect = true
            };

            if (openFileDialog.ShowDialog() != true) return;

            foreach (string filePath in openFileDialog.FileNames)
            {
                var fileInfo = new FileInfo(filePath);
                string newPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Documentos", SelectedCausa.Id.ToString(), fileInfo.Name);
                Directory.CreateDirectory(Path.GetDirectoryName(newPath));
                File.Copy(filePath, newPath, true);

                var documento = new Documento
                {
                    Id = new Random().Next(1000, 9999),
                    Nombre = fileInfo.Name,
                    Tipo = fileInfo.Extension,
                    FechaCreacion = DateTime.Now,
                    RutaArchivo = newPath
                };

                SelectedCausa.Documentos.Add(documento);
                Documentos.Add(documento);
            }
        }

        private void ExportarDocumento(object obj)
        {
            if (!(obj is Documento documento)) return;

            SaveFileDialog saveFileDialog = new SaveFileDialog
            {
                FileName = documento.Nombre,
                Filter = "Todos los archivos (*.*)|*.*"
            };

            if (saveFileDialog.ShowDialog() == true)
            {
                File.Copy(documento.RutaArchivo, saveFileDialog.FileName, true);
            }
        }

        private void EliminarDocumento(object obj)
        {
            if (!(obj is Documento documento)) return;

            // Opcional: eliminar el archivo físico
            // if (File.Exists(documento.RutaArchivo))
            // {
            //     File.Delete(documento.RutaArchivo);
            // }

            SelectedCausa.Documentos.Remove(documento);
            Documentos.Remove(documento);
        }

        private bool CanExportOrDelete(object obj)
        {
            return obj is Documento;
        }
    }
}