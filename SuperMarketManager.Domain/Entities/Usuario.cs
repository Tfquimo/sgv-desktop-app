namespace SuperMarketManager.Domain.Entities
{
    public class Usuario
    {
        public int Id { get; set; }
        public string NomeCompleto { get; set; }
        public string Username { get; set; }
        public string SenhaHash { get; set; }
        public int PerfilId { get; set; }
        public bool Ativo { get; set; }

        public Usuario()
        {
            NomeCompleto = "";
            Username = "";
            SenhaHash = "";
            Ativo = true;
        }
    }
}
