static void Main(string[] args)
{
    Console.WriteLine("LAVORIAMO CON LE STRINGHE");
    /*
                string s1 = "";
                s1 = "È possibile: concatenare (unire) più stringhe in una SOLA;";
                string s2 = "estrarre una porzione specifica di testo da una stringa esistente tramite funzioni come STRINGA.ESTRAI";

                string s = "";
                //voglio sapere quanto è lunga la stringa s1
                Console.WriteLine("stampare lunghezza");
                int iLunghezza = s1.Length;
                Console.WriteLine("la stringa è lunga: "+iLunghezza);
                Console.ReadLine();

                //trasformare tutto in maiuscolo
                Console.WriteLine("Trasformare s1 tutta in maiuscolo");
                string s3=s1.ToUpper();
                Console.WriteLine(s1+"\n"+s3);
                Console.ReadLine();

                //trasformare tutto in minuscolo
                Console.WriteLine("Trasformare s1 tutta in maiuscolo");
                string s4 = s1.ToLower();
                Console.WriteLine(s1 + "\n" + s4);
                Console.ReadLine();
    */
    //possiamo ricerca una sottostringa in una stringa
    //ad esempio se contiene la parola frutta!

    /*
                //CHIEDERE AL PROF MOUSSA la funzione contains!
               string s = "gelato, frutta, pane";

                int iPosizione = s.IndexOf("frutta");
                //indexOF se trova la sottostringa "frutta" ci da la posizione in cui si trova, se non esiste ci da -1
                Console.WriteLine("posizione-->"+iPosizione);
                if (iPosizione > -1)
                {
                    Console.WriteLine("parola trovata");
                }
                else {
                    Console.WriteLine("nessuna corrispondenza trovata");
                }
               Console.ReadKey();
    */
    //possiamo estrarre un pezzo da una stringa a partire da una posizione per una data lunghezza caratteri
    //ad esempio estraoamo tutto quello che c'è tra le 2 parentesi tonde
    string p = "Puoi contestualmente alla formalizzazione dell'accordo ( cioè quando ti invierò la PEC) emettere la fattura";
    //idea: cerco la (, poi cerco la ) e prelevo quello che c'è in mezzo!
    int i = p.IndexOf("(");
    if (i > -1)
    {
        int j = p.IndexOf(")");
        if (j > -1)
        {
            //ho trovato sia ( che ")"
            string pp = p.Substring(i + 1, j - i - 1);
            Console.WriteLine(pp);
        }
    }

    //
}
