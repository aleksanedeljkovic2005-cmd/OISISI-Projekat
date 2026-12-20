using System;
using System.Collections.Generic;
using System.Text;

namespace Core.DAO
{
    public static class Skladiste
    {
        public static PosetilacDAO Posetioci { get; } = new PosetilacDAO();
        public static KupovinaDAO Kupovine { get; } = new KupovinaDAO();
        public static IzdavacDAO Izdavaci { get; } = new IzdavacDAO();
        public static AdresaDAO Adrese { get; } = new AdresaDAO();
        public static AutorDAO Autori { get; } = new AutorDAO();
        public static KnjigaDAO Knjige { get; } = new KnjigaDAO();
    }
}
