using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.ComTypes;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms.VisualStyles;
using static GAlbum.CInfoTreeView;

namespace GAlbum
{
    public class CNomeFile
    {
        // ==================================================================================================================
        // Descrizione della classe CNome File
        // ==================================================================================================================
        //
        // E:\Angelo\Prj\GAlbum\AreaArchivioBaseFoto\ArchvioTest_01\Acquisire\Andalusia\Granada\2025-05-07\Pomeriggio\GiroInTreno\JPEG\IMG_0146.jpg
        // |                                                                                                                                      |
        // |                                                                                                                                      |
        // ___  Z _________________________________________________________________________________________________________________________________
        //
        // Z = pathNomeFile
        //
        //
        //
        // E:\Angelo\Prj\GAlbum\AreaArchivioBaseFoto\ArchvioTest_01\Acquisire\Andalusia\Granada\2025-05-07\Pomeriggio\GiroInTreno\JPEG\IMG_0146.jpg
        // |                                                       |         |         |                             |           |    |        |   |
        // |                                                       |         |         |                             |           |    |        |   |
        // |                                                       |         |         |                             |           |    |        |   |
        // |___  A ________________________________________________|___ B ___|____ C __|___ D _______________________|___ E _____|_ F |___ G __|_H_|
        //
        // A = pathArchivioAttivo
        // B = dirSezione
        // C = dirArchivio
        // D = DirInterno anche se a tutti gli effetti è un dirInterno
        // E = dirRamo
        // F = dirFoglia
        // G = nome
        // H = estensione
        //
        // ==================================================================================================================
        // Proprietà
        // ==================================================================================================================
        //
        // ------------------------------------------------------------------------------------------------------------------
        // Costanti
        private const char SD = '\\';   // Separatore di directory
        //
        // ------------------------------------------------------------------------------------------------------------------
        // Porzioni del path Nome file
        //
        private string pathArchivioAttivo;      // A
        private string dirSezione;              // B
        private string dirArchivio;             // C
        private string dirInterno;              // D
        private string dirRamo;                 // E
        private string dirFoglia;               // F
        private string nome;                    // G
        private string estensione;              // H
        //
        // ------------------------------------------------------------------------------------------------------------------
        // 
        // ------------------------------------------------------------------------------------------------------------------
        // Archivio attivo
        //
        /// <summary>
        /// Path sarchivio attivo = A     SOLO lettura
        /// </summary>
        public string PathArchivioAttivo { get => pathArchivioAttivo; /* set => pathArchivioAttivo = value;*/ }
        //
        // ------------------------------------------------------------------------------------------------------------------
        //
        // ------------------------------------------------------------------------------------------------------------------
        // Sezione
        //
        /// <summary>
        /// Dir sezione
        /// </summary>
        public string DirSezione { get => dirSezione; set { dirSezione = value; Popola(); } }
        /// <summary>
        /// Path sezione = A + B
        /// </summary>
        //public string PathSezione { get => pathArchivioAttivo +  SD + dirSezione; /* set => pathSezione = value; */ }
        public string PathSezione { get => pathSezione; /* set => pathSezione = value; */ }
        private string pathSezione;
        /// <summary>
        /// Se conforme = TRUE significa che la il path è con forme alle regole stabilite
        /// </summary>
        public bool PathSezioneConforme { get => pathSezioneConforme; /* set => pathSzioneConforme = value;*/ }
        private bool pathSezioneConforme;

        // ------------------------------------------------------------------------------------------------------------------
        // Archivio
        //
        /// <summary>
        /// Dir Archivio
        /// </summary>
        public string DirArchivio { get => dirArchivio; set { dirArchivio = value; Popola(); } }
        /// <summary>
        /// pathArchivio =  A + B + C 
        /// </summary>
        public string PathArchivio { get => pathArchivio; /*set => pathArchivio = value;*/ }
        private string pathArchivio;
        /// <summary>
        /// Se conforme = TRUE significa che la il path è con forme alle regole stabilite
        /// </summary>
        public bool PathArchivioConforme { get => pathArchivioConforme; /* set => pathArchivioConforme = value;*/ }
        private bool pathArchivioConforme;


        // ------------------------------------------------------------------------------------------------------------------
        // dirInterno anche se a tutti gli effetti è un path
        //
        /// <summary>
        /// pathInterno
        /// </summary>
        public string DirInterno { get => dirInterno; set { dirInterno = value; Popola(); } }
        /// <summary>
        ///  PathInterno =  A + B + C + D
        /// </summary>
        public string PathInterno { get => pathInterno; /*set => pathInterno = value;*/
        }
        private string pathInterno;
        /// <summary>
        /// Se conforme = TRUE significa che la il path è con forme alle regole stabilite
        /// </summary>
        public bool PathInternoConforme { get => pathInternoConforme; /* set => pathInternoConforme = value; */}
        private bool pathInternoConforme;

        // ------------------------------------------------------------------------------------------------------------------
        // Ramo
        //
        /// <summary>
        /// DirRamo
        /// </summary>
        public string DirRamo { get => dirRamo; set { dirRamo = value; Popola(); } }
        /// <summary>
        /// PathDirRamo = A + B + C + D + E
        /// </summary>
        public string PathRamo { get => pathRamo; /*set => pathRamo = value;*/ }
        private string pathRamo;
        /// <summary>
        /// Se conforme = TRUE significa che la il path è con forme alle regole stabilite
        /// </summary>
        public bool PathRamoConforme { get => pathRamoConforme; set => pathRamoConforme = value; }
        private bool pathRamoConforme;

        // ------------------------------------------------------------------------------------------------------------------
        // Foglia
        //
        /// <summary>
        /// DirFoglia
        /// </summary>
        public string DirFoglia { get => dirFoglia; set { dirFoglia = value; Popola(); } }
        /// <summary>
        /// pathDirFoglia= A + B + C + D + E + F
        /// </summary>
        public string PathFoglia { get => pathFoglia; /*set => pathDirFoglia = value;*/ }
        private string pathFoglia;
        /// <summary>
        ///  se conforme = TRUE significa che la il path è con forme alle regole stabilite
        /// </summary>
        public bool PathFogliaConforme { get => pathFogliaConforme; /*set => pathFogliaConforme = value;*/ }
        private bool pathFogliaConforme;

        // ------------------------------------------------------------------------------------------------------------------
        // Nome
        //
        /// <summary>
        /// Nome
        /// </summary>
        public
            string Nome { get => nome; set { nome = value; Popola(); } }

        // ------------------------------------------------------------------------------------------------------------------
        // Estensione
        //
        /// <summary>
        /// Estensione
        /// </summary>
        public string Estensione { get => estensione; set { estensione = value; Popola(); } }

        // ------------------------------------------------------------------------------------------------------------------
        // Nome file = Nome + estensione = G  + H
        //
        /// <summary>
        /// NomeFile
        /// </summary>
        /// 
        public string NomeFile { get => nomeFile; set => SetNomeFile(value); }
        private string nomeFile;
        /// <summary>
        /// pathNomeFile = A + B + C + D + E + F + G + H  
        /// </summary>
        public string PathNomeFile { get => pathNomeFile; /*set => pathNomeFile = value;*/ }
        private string pathNomeFile;
        /// <summary>
        /// NomeFileOk = true quando esiste none e estensione
        /// </summary>
        public bool NomeFileOK { get => nomeFileOK; set => nomeFileOK = value; }
        private bool nomeFileOK;
        /// <summary>
        ///  se conforme = TRUE significa che la il path è con forme alle regole stabilite
        /// </summary>
        public bool PathNomeFileConforme { get => pathNomeFileConforme; /*set => pathNomeFileConforme = value;*/ }
        private bool pathNomeFileConforme;
        /// <summary>
        /// rende true se il file esiste
        /// </summary>
        public bool PathNomeFileEsiste { get => File.Exists(pathNomeFile); /* set => pathNomeFileEsiste = value; */ }

        // ==================================================================================================================
        /// <summary>
        /// Mette qui i refatoring generati automaticamente
        /// </summary>
        private bool mettiloQui;
        public bool MettiloQui { get => mettiloQui; set => mettiloQui = value; }






        // ==================================================================================================================
        // Metodi
        // ==================================================================================================================
        //
        /// <summary>
        /// Costruttore
        /// </summary>
        /// <param name="pathArchivioAttivo"></param>
        public CNomeFile(string pathArchivioAttivo)
        {
            // Assegna path archivio base
            this.pathArchivioAttivo = pathArchivioAttivo;

            // inizializzare le porzioni del path nome file
            AzzeraPorzioni();

        }
        /// <summary>
        /// Azzera tutte le porzioni del path nome file ad eccezione del pathArchivioAttivo
        /// </summary>
        protected void AzzeraPorzioni()
        {
            DirSezione = String.Empty;              // B
            DirArchivio = String.Empty;             // C
            DirInterno = String.Empty;              // D
            DirRamo = String.Empty;                 // E
            DirFoglia = String.Empty;               // F
            Nome = String.Empty;                    // G
            Estensione = String.Empty; ;            // H

            Popola();

        }
        /// <summary>
        /// Scompone il nome del file estrando nome e estensione
        /// </summary>
        /// <param name="nomeDelFile"></param>
        /// <returns></returns>
        private GstErrori.EErrore ScomponeNomeFile(string nomeDelFile)
        {
            string[] campiNome = nomeDelFile.Split('.');
            if (campiNome.Length != 2)
            {
                if (campiNome.Length > 2)
                {
                    this.estensione = campiNome[campiNome.Length - 1];
                    this.nome = nomeDelFile.Remove(nomeDelFile.Length - estensione.Length - 1, estensione.Length + 1);
                }
                else
                {
                    return GstErrori.EErrore.E0001_NOK;
                }
            }
            else
            {
                this.nome = campiNome[0];
                this.estensione = campiNome[1];
            }

            return GstErrori.EErrore.E0000_OK;
        }
        /// <summary>
        /// Set del pathNomeFile
        /// </summary>
        /// <param name="pathNomeFile"></param>
        /// <returns></returns>
        public GstErrori.EErrore SetPathNomeFile(string pathNomeFile)
        {

            // verifica che il path contenga il pathArchvioAttivo
            string locPathArchivioAttivo = pathNomeFile.Remove(PathArchivioAttivo.Length, pathNomeFile.Length - PathArchivioAttivo.Length);
            if (locPathArchivioAttivo.ToLower() != PathArchivioAttivo.ToLower())
            {
                AzzeraPorzioni();
                return GstErrori.EErrore.E0001_NOK;
            }

            // Estrae la porzione di archivio a valle dell'archvio attivo
            string pathNomeFileInterno = pathNomeFile.Substring(PathArchivioAttivo.Length + 1);

            // scompone il pathNomeFileInterno in campi e Verifica che ci siano i campi minimi
            string[] campi = pathNomeFileInterno.Split(SD);
            if (campi.Length < 3)
            {
                AzzeraPorzioni();
                return GstErrori.EErrore.E0001_NOK;
            }

            // Estrae il nome della sezione
            this.dirSezione = campi[0];

            // Estrae il nome dell'archivio 
            this.dirArchivio = campi[1];

            // estrae nome e estensione 
            GstErrori.EErrore esito = ScomponeNomeFile(campi[campi.Length - 1]);
            if (esito != GstErrori.EErrore.E0000_OK)
            {
                AzzeraPorzioni();
                return GstErrori.EErrore.E0001_NOK;
            }
            //string LNomeFile = campi[campi.Length - 1];
            //string[] campiNome = LNomeFile.Split('.');
            //if (campiNome.Length != 2)
            //{
            //    if (campiNome.Length > 2)
            //    {
            //        this.estensione = campiNome[campiNome.Length - 1];
            //        this.nome = LNomeFile.Remove(LNomeFile.Length - estensione.Length - 1, estensione.Length + 1);
            //    }
            //    else
            //    {
            //        AzzeraPorzioni();
            //        return GstErrori.EErrore.E0001_NOK;
            //    }
            //}
            //else
            //{ 
            //    this.nome = campiNome[0];
            //    this.estensione = campiNome[1];
            //}

            // estrarre il nome della foglia
            if (campi.Length < 4)
            {
                this.dirFoglia = string.Empty;
                this.dirRamo = string.Empty;
                this.dirInterno = string.Empty;
                //return GstErrori.EErrore.E0000_OK;
            }
            else
            {
                this.dirFoglia = campi[campi.Length - 2];
            }

            // estrarre il nome del ramo 
            if (campi.Length < 5)
            {
                this.dirRamo = string.Empty;
                this.dirInterno = string.Empty;
                //return GstErrori.EErrore.E0000_OK;
            }
            else
            {
                this.dirRamo = campi[campi.Length - 3];
            }

            // estrarre il nome del path interno 
            if (campi.Length < 6)
            {
                this.dirInterno = string.Empty;
                //return GstErrori.EErrore.E0000_OK;
            }
            else
            {
                this.dirInterno = campi[2];
                for (int i = 3; i < campi.Length - 3; i++)
                {
                    this.dirInterno = this.dirInterno + SD + campi[i];
                }
            }

            // Popola variabili derivate
            Popola();

            return GstErrori.EErrore.E0000_OK;
        }      
        /// <summary>
        /// Set del pathArchivio
        /// </summary>
        /// <param name="pathNomeFile"></param>
        /// <returns></returns>
        public GstErrori.EErrore SetPathArchivio(string pathArchivio)
        {
            // Azzera le pozioni di path
            AzzeraPorzioni();

            // verifica che il path contenga il pathArchvioAttivo
            string locPathArchivioAttivo = pathNomeFile.Remove(PathArchivioAttivo.Length, pathNomeFile.Length - PathArchivioAttivo.Length);
            if (locPathArchivioAttivo.ToLower() != PathArchivioAttivo.ToLower())
            {
                //AzzeraPorzioni();
                return GstErrori.EErrore.E0001_NOK;
            }

            // Estrae la porzione di archivio a valle dell'archvio attivo
            string pathArchivioInterno = pathArchivio.Substring(PathArchivioAttivo.Length + 1);

            // scompone il pathNomeFileInterno in campi e Verifica che ci siano i campi minimi
            string[] campi = pathArchivioInterno.Split(SD);
            if (campi.Length != 2)
            {
                //AzzeraPorzioni();
                return GstErrori.EErrore.E0001_NOK;
            }

            // Estrae il nome della sezione
            this.dirSezione = campi[0];

            // Estrae il nome dell' archivio 
            this.dirArchivio = campi[1];

            // Popola variabili derivate
            Popola();

            return GstErrori.EErrore.E0000_OK;
        }
        /// <summary>
        /// Popola tutte le variabili derivate 
        /// </summary>
        private void Popola()
        {
            // popola Sezione
            if (dirSezione == string.Empty)
            {
                pathSezione = PathArchivioAttivo;
                pathSezioneConforme = false;
            }
            else
            {
                pathSezione = PathArchivioAttivo + SD + dirSezione;
                pathSezioneConforme = true; ;
            }

            // popola Archivio
            if (dirArchivio == string.Empty)
            {
                pathArchivio = pathSezione;
                pathArchivioConforme = false;
            }
            else
            {
                pathArchivio = pathSezione + SD + dirArchivio;
                pathArchivioConforme = pathSezioneConforme;
            }

            // popola dirInterno
            if (dirInterno == string.Empty)
            {
                pathInterno = pathArchivio;
                pathInternoConforme = pathArchivioConforme; /* false; */
            }
            else
            {
                pathInterno = pathArchivio + SD + dirInterno;
                pathInternoConforme = pathArchivioConforme;
            }

            // popola dirRamo
            if (dirRamo == string.Empty)
            {
                pathRamo = pathInterno;
                pathRamoConforme = pathInternoConforme;  /* false ; */
            }
            else
            {
                pathRamo = pathInterno + SD + dirRamo;
                pathRamoConforme = pathInternoConforme;
            }

            // popola  DirFoglia
            if (dirFoglia == string.Empty)
            {
                pathFoglia = pathRamo;
                pathFogliaConforme = false;
            }
            else
            {
                pathFoglia = pathRamo + SD + dirFoglia;
                pathFogliaConforme = pathRamoConforme;
            }

            // popola nome file
            if ((nome == string.Empty) || (estensione == string.Empty))
            {
                nomeFile = string.Empty;
                nomeFileOK = false;

                pathNomeFile = pathFoglia;
                pathNomeFileConforme = false;
            }
            else
            {
                nomeFile = nome + "." + estensione;
                nomeFileOK = true;


                pathNomeFile = pathFoglia + SD + nomeFile;
                pathNomeFileConforme = pathFogliaConforme;
            }

        }
        /// <summary>
        /// imposta il nome del file
        /// </summary>
        /// <param name="nomeFile"></param>
        /// <returns></returns>
        public GstErrori.EErrore SetNomeFile(String nomeDelFile)
        {
            // estrae nome e estensione
            GstErrori.EErrore esito = ScomponeNomeFile(nomeDelFile);
            if (esito != GstErrori.EErrore.E0000_OK)
            {
                AzzeraPorzioni();
                return GstErrori.EErrore.E0001_NOK;
            }



            //string[] campiNome = nomeDelFile.Split('.');
            //if (campiNome.Length != 2)
            //{
            //    AzzeraPorzioni();
            //    return GstErrori.EErrore.E0001_NOK;
            //}

            //// Assegna nome ed estensione
            //this.nome = campiNome[0];
            //this.estensione = campiNome[1];

            // Ripopola tutto
            Popola();

            return GstErrori.EErrore.E0000_OK;
        }
        /// <summary>
        /// Sposta un file
        /// </summary>
        /// <param name="pathNomeFilesSrc"></param>
        /// <returns></returns>
        public GstErrori.EErrore SpostaFile(string pathNomeFileSrc, bool cercaNuovoNome = true)
        {

            // crea la directory destinazione
            GstErrori.EErrore esito = CreaDirectory(pathFoglia);
            if (esito != GstErrori.EErrore.E0000_OK)
            {
                return esito;
            }

            // verificare che non esista il file nella destinazione
            if (PathNomeFileEsiste)
            {
                // verifica se deve cercare un nuovo nome
                if (cercaNuovoNome)
                {
                    esito = NumeraNome();
                    if (esito != GstErrori.EErrore.E0000_OK)
                        return esito;
                }
                else
                    return GstErrori.EErrore.E1371_FileDestinazioneEsiste;
            }


            // Esegue lo spostamento del file
            try
            {
                File.Move(pathNomeFileSrc, pathNomeFile);
            }
            catch (IOException errore)
            {
                return GstErrori.EErrore.E0001_NOK;
            }

            return GstErrori.EErrore.E0000_OK;
        }
        /// <summary>
        /// Verifica che non ci sia un file uguale a quello specificato  a partire dalla directory sezione 
        /// </summary>
        /// <param name="fileCercato"></param>
        /// <returns></returns>
        public GstErrori.EErrore VerificaFileAssenteInSezione(CNomeFile fileCercato, bool confrontaFoglia = true)
        {
            // recupera il path di tutti i file contenuti in questa directory e le sue subdirerectory
            string[] listaPathFile = Directory.GetFiles(pathSezione, fileCercato.nomeFile, SearchOption.AllDirectories);

            // verifica la dimensione della lista, se uguale a 0 il file non esiste nella sezione 
            if (listaPathFile.Length == 0)
            {
                return GstErrori.EErrore.E0000_OK;
            }

            // Estrae le dimensioni di file cercato
            FileInfo fileCercatoInfo = new FileInfo(fileCercato.PathNomeFile);
            long fileCercatoLength = fileCercatoInfo.Length;

            // Estrae la data di ultimo accesso del file cercato
            DateTime fileCercatoData = File.GetLastWriteTime(fileCercato.PathNomeFile);
            DateTime fileCercatoDataUTC = File.GetLastWriteTimeUtc(fileCercato.PathNomeFile);

            // Estrae la foglia del file cercato
            string fileCercatoFoglia = fileCercato.DirFoglia.ToUpper();

            // Crea la classe per il file trovato
            CNomeFile CFileTrovato = new CNomeFile(PathArchivioAttivo);

            // definizione variabili condizioni
            bool ugualeNome = true;
            bool ugualeDimensione = false;
            bool ugualeData = false;
            bool ugualeFoglia = false;


            // analizza i file della lista 
            foreach (var fileTrovato in listaPathFile)
            {
                // Estrae la dimensione del file trovato
                FileInfo fileTrovatoInfo = new FileInfo(fileTrovato);
                long fileTrovatoLength = fileTrovatoInfo.Length;
                // esegue il confronto delle dimensioni del file
                ugualeDimensione = (fileCercatoLength == fileTrovatoLength);


                // Estrae la data di ultimo accesso del file trovato
                DateTime fileTrovatoData = File.GetLastWriteTime(fileTrovato);
                DateTime fileTrovatoDataUTC = File.GetLastWriteTimeUtc(fileTrovato);
                // esegue il confronto tra le date dei file
                int resoConfrontoData = fileCercatoData.CompareTo(fileTrovatoData);
                ugualeData = (resoConfrontoData == 0);

                // controla se deve valutare la foglia
                if (confrontaFoglia)
                {
                    // Estrae la foglia del file trovato
                    CFileTrovato.SetPathNomeFile(fileTrovato);
                    string fileTrovatoFoglia = CFileTrovato.DirFoglia.ToUpper();
                    // Confronta le foglie dei file
                    ugualeFoglia = (fileCercatoFoglia == fileTrovatoFoglia);
                }
                else
                {
                    ugualeFoglia = true;
                }

                // verifica le condizioni di confronto cioè, se i file sono uguali
                //
                // Escluso la verifica sulla data perchè, è ambigua.
                //
                //if (ugualeNome && ugualeDimensione && ugualeData && ugualeFoglia)
                if (ugualeNome && ugualeDimensione && ugualeFoglia)
                {
                        // se arriva qui significa che i file sono uguali 
                        return GstErrori.EErrore.E0001_NOK;
                }
            }

            return GstErrori.EErrore.E0000_OK;
        }
        /// <summary>
        /// copia il file specificato
        /// </summary>
        /// <param name="fileCercato"></param>
        /// <returns></returns>
        public GstErrori.EErrore CopiaFile(CNomeFile fileSrc)
        {
            GstErrori.EErrore esito = GstErrori.EErrore.E0001_NOK;

            // verica che il file sorgente esista 
            if (!fileSrc.PathNomeFileEsiste)
            {
                return GstErrori.EErrore.E1360_FileSorgenteNonEsiste;
            }

            // crea la directory destinazione
            esito = CreaDirectory(pathFoglia);
            if (esito != GstErrori.EErrore.E0000_OK)
            {
                return esito;
            }

            // verifica se il file destinazione esiste già
            if (PathNomeFileEsiste)
            {
                return GstErrori.EErrore.E1371_FileDestinazioneEsiste;
            }

            // esegue la copia 
            try
            {
                File.Copy(fileSrc.PathNomeFile, PathNomeFile);
            }
            catch (IOException errore)
            {
                return GstErrori.EErrore.E1364_FileSorgenteNonCopiato;
            }


            return GstErrori.EErrore.E0000_OK;
        }
        /// <summary>
        /// crea le directtory 
        /// </summary>
        /// <param name="pathDir"></param>
        /// <returns></returns>
        public GstErrori.EErrore CreaDirectory(string pathDir)
        {
            // crea la directory specificata se non esiste
            try
            {
                Directory.CreateDirectory(pathDir);
            }
            catch (IOException errore)
            {
                return GstErrori.EErrore.E1300_DirectoryNonEsiste;
            }

            return GstErrori.EErrore.E0000_OK;
        }
        /// <summary>
        /// modifica il nome aggiungendo un post fisso numerico, finche trova un nome che non esiste 
        /// </summary>
        /// <returns></returns>
        private GstErrori.EErrore NumeraNome()
        {
            // salva il valore originale di nome
            string salvaNome = nome;

            // numero del posfisso
            int numero = 2;

            int numeroCicli = 1000;
            while (numeroCicli > 0)
            {
                numeroCicli--;

                //  compone il nome nuovo 
                Nome = salvaNome + "(" + numero + ")";

                // verica se il file esiste 
                if (PathNomeFileEsiste)
                {
                    // il file esiste ne cerco un altro 
                    numero++;
                }
                else
                {   // il file  non esiste,  esce
                    return GstErrori.EErrore.E0000_OK;
                } 

            }


            // rimette le cose come all'originale 
            Nome = salvaNome;


            return GstErrori.EErrore.E0001_NOK;
        }
        /// <summary>
        /// rimuove da path indicato il path dell'archivio base
        /// </summary>
        /// <param name="pathTotale"></param>
        /// <returns></returns>
        public string GetPathRelativo(string pathTotale)
        {
            // verifica che il path contenga il pathArchvioAttivo
            string locPathArchivioAttivo = pathTotale.Remove(PathArchivioAttivo.Length, pathTotale.Length - PathArchivioAttivo.Length);
            if (locPathArchivioAttivo.ToLower() != PathArchivioAttivo.ToLower())
            {
                return "???";
            }

            // Estrae la porzione di archivio a valle dell'archvio attivo
            string pathRelativo = pathTotale.Substring(PathArchivioAttivo.Length + 1);


            return pathRelativo;
        }
        /// <summary>
        /// Rende la data di acqusizione di un file in particolare di una foto
        /// </summary>
        /// <returns></returns>
        public DateTime GetDataAcquisizione()
        {
            CFileInfo fileInfo = new CFileInfo();
            DateTime dataAcquisizione;

            //GstErrori.EErrore esito = fileInfo.GetDataAcquisizione(pathNomeFile, out dataAcquisizione);
            GstErrori.EErrore esito = fileInfo.GetDataAcquisizione(this, out dataAcquisizione);
            return dataAcquisizione;
        }
        /// <summary>
        /// Rende TRUE se la il nome della directory della foglia è compresa nella lista delle foglie standard
        /// </summary>
        /// <returns></returns>
        public bool DirFogliaStandard()
        {
            switch (dirFoglia.ToLower())
            {
                case "heic":
                case "jpeg":
                case "raw":
                    return true;

                case "icone":
                case "istagram":
                case "schermo":
                    return true;

                default:
                    return false;
            }
        }
        /// <summary>
        /// Cerca il file specificato 
        /// </summary>
        /// <param name="fileCercato"></param>
        /// <returns></returns>
        public GstErrori.EErrore TrovaFile(CNomeFile fileCercato, bool confrontaFoglia = true)
        {
                        GstErrori.EErrore esito;

            //  compone il nome del file cercato senza l'estensione
            CNomeFile fileCercatoNE = new CNomeFile(fileCercato.pathArchivioAttivo);
            esito = fileCercatoNE.SetPathNomeFile(fileCercato.pathNomeFile);
            if (esito != GstErrori.EErrore.E0000_OK)
                return esito;
            fileCercatoNE.Estensione = "*";

            string pathNoneFileNE = fileCercatoNE.nomeFile;

            // recupera il path di tutti i file contenuti in questa directory e le sue subdirerectory
            string[] listaPathFile = Directory.GetFiles(pathArchivio, fileCercatoNE.nomeFile, SearchOption.AllDirectories);

            // verifica la dimensione della lista, se uguale a 0 il file non esiste nella sezione 
            if (listaPathFile.Length == 0)
            {
                return GstErrori.EErrore.E0000_OK;
            }

            //return GstErrori.EErrore.E0001_NOK;

            //// Estrae le dimensioni di file cercato
            //FileInfo fileCercatoInfo = new FileInfo(fileCercato.PathNomeFile);
            //long fileCercatoLength = fileCercatoInfo.Length;

            //// Estrae la data di ultimo accesso del file cercato
            //DateTime fileCercatoData = File.GetLastWriteTime(fileCercato.PathNomeFile);
            //DateTime fileCercatoDataUTC = File.GetLastWriteTimeUtc(fileCercato.PathNomeFile);

            // Estrae la foglia del file cercato
            string fileCercatoFoglia = fileCercato.DirFoglia.ToUpper();

            // Crea la classe per il file trovato
            CNomeFile CFileTrovato = new CNomeFile(PathArchivioAttivo);

            // definizione variabili condizioni
            //bool ugualeNome = true;
            //bool ugualeDimensione = false;
            //bool ugualeData = false;
            bool ugualeFoglia = false;


            // analizza i file della lista 
            foreach (var fileTrovato in listaPathFile)
            {
                // compone la classe del file trovato
                CFileTrovato.SetPathNomeFile(fileTrovato);

                // Estrae la dimensione del file trovato
                //FileInfo fileTrovatoInfo = new FileInfo(fileTrovato);
                //long fileTrovatoLength = fileTrovatoInfo.Length;
                //// esegue il confronto delle dimensioni del file
                //ugualeDimensione = (fileCercatoLength == fileTrovatoLength);


                // Estrae la data di ultimo accesso del file trovato
                //DateTime fileTrovatoData = File.GetLastWriteTime(fileTrovato);
                //DateTime fileTrovatoDataUTC = File.GetLastWriteTimeUtc(fileTrovato);
                //// esegue il confronto tra le date dei file
                //int resoConfrontoData = fileCercatoData.CompareTo(fileTrovatoData);
                //ugualeData = (resoConfrontoData == 0);

                // controla se deve valutare la foglia
                //if (confrontaFoglia)
                //{
                //    // Estrae la foglia del file trovato
                //    CFileTrovato.SetPathNomeFile(fileTrovato);
                //    string fileTrovatoFoglia = CFileTrovato.DirFoglia.ToUpper();
                //    // Confronta le foglie dei file
                //    ugualeFoglia = (fileCercatoFoglia == fileTrovatoFoglia);
                //}
                //else
                //{
                //    ugualeFoglia = true;
                //}

                // confronta la foglia
                string fileTrovatoFoglia = CFileTrovato.DirFoglia.ToUpper();
                // Confronta le foglie dei file
                //ugualeFoglia = (fileCercatoFoglia == fileTrovatoFoglia);





                //// verifica le condizioni di confronto cioè, se i file sono uguali
                ////
                //// Escluso la verifica sulla data perchè, è ambigua.
                ////
                ////if (ugualeNome && ugualeDimensione && ugualeData && ugualeFoglia)
                //if (ugualeNome && ugualeDimensione && ugualeFoglia)
                //{
                //    // se arriva qui significa che i file sono uguali 
                //    return GstErrori.EErrore.E0001_NOK;
                //}
            }

            return GstErrori.EErrore.E0000_OK;
        }
        /// <summary>
        /// Cerca il file specificato nel path di ricerca specificato
        /// </summary>
        /// <param name="fileCercato"></param>
        /// <param name="pathRicerca"></param>
        /// <returns></returns>
        public string [] TrovaFile2(CNomeFile fileCercato, string pathRicerca)
        {
            GstErrori.EErrore esito;

            //  compone il nome del file cercato senza l'estensione
            //CNomeFile fileCercatoNE = new CNomeFile(fileCercato.pathArchivioAttivo);
            //esito = fileCercatoNE.SetPathNomeFile(fileCercato.pathNomeFile);
            //if (esito != GstErrori.EErrore.E0000_OK)
            //    return esito;
            //fileCercatoNE.Estensione = "*";

            string pathNoneFileNE = fileCercato.nomeFile;

            // recupera il path di tutti i file contenuti in questa directory e le sue subdirerectory
            string[] listaPathFile = Directory.GetFiles(pathRicerca, fileCercato.nomeFile, SearchOption.AllDirectories);
            return listaPathFile;

        }



    }// fine class CNomeFile
}// fine namespace GAlbum
