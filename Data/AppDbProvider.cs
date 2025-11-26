using Dapper;
using Microsoft.Data.Sqlite;

namespace MovieAPI.Data
{
   public class AppDbProvider
   {
      private string ConnectionString { get; }


      public AppDbProvider(IHostEnvironment host)
      {
         //var dbDirectory = Directory.GetCurrentDirectory();
         var dbDirectory = host.ContentRootPath;

         var dbPath = Path.Combine(dbDirectory, "app.db");

         ConnectionString = $"Data Source={dbPath}";



         if (!File.Exists(dbPath))
         {
            if (!Directory.Exists(dbDirectory)) Directory.CreateDirectory(dbDirectory);

            Console.WriteLine($"[Info] banco de dados criado em: {dbPath}");

            Initialize();
         }

      }


      public SqliteConnection NewConnection() => new(ConnectionString);



      private void Initialize()
      {
         using var connection = NewConnection();

         connection.Open();

         var transaction = connection.BeginTransaction();

         try
         {
            connection.Execute(
               $"""
                  CREATE TABLE IF NOT EXISTS `users` (
                  id                CHAR(36) NOT NULL PRIMARY KEY,
                  user_name         VARCHAR(80) COLLATE NOCASE NOT NULL UNIQUE,
                  email             VARCHAR(80) COLLATE NOCASE DEFAULT NULL UNIQUE,
                  password_hash     CHAR(60) NOT NULL,
                  created_at        DATETIME NOT NULL,
                  user_type         VARCHAR(10) DEFAULT 'user'
                  );

                  CREATE TABLE IF NOT EXISTS `refresh_tokens`(
                  user_id     CHAR(36) NOT NULL PRIMARY KEY,
                  expires     DATETIME NOT NULL,
                  token       CHAR(48) NOT NULL,

                  CONSTRAINT FK_user_id FOREIGN KEY (user_id) REFERENCES users(id) ON DELETE CASCADE
                  );

                  {MovieCommands}

                  {LoadMovies}
                """,
               transaction: transaction
            );

            transaction.Commit();

         }
         catch
         {
            transaction.Rollback();

            Console.WriteLine("Ocorreu um erro na criação do banco de dados!");
            throw;
         }


      }



      private const string MovieCommands =
      """
      CREATE TABLE IF NOT EXISTS movies (
      movie_id         CHAR(15) PRIMARY KEY NOT NULL,
      movie_name       VARCHAR(100) NOT NULL UNIQUE,
      cover_path       VARCHAR(100) NULL,
      description      TEXT NULL,
      genres           TEXT NULL,
      released_at       NOT NULL 
      );

      CREATE TABLE IF NOT EXISTS favorites(
      id              INTEGER PRIMARY KEY NOT NULL,
      fk_user_id      CHAR(36) NOT NULL,
      fk_movie_id     CHAR(15) NOT NULL,
      added_at        TIMESTAMP DEFAULT CURRENT_TIMESTAMP,

      FOREIGN KEY (fk_movie_id) REFERENCES movies(movie_id) ON DELETE CASCADE
      FOREIGN KEY (fk_user_id) REFERENCES users(id) ON DELETE CASCADE
      );    
      """;



      private const string LoadMovies =
      """
      INSERT or ignore INTO movies (movie_id, movie_name, cover_path, description, genres, released_at) VALUES
      ('a2ks0asddsQMxop', 'Aventura Cósmica', 'cover/aventura-cosmica.webp', 'Exploração espacial em busca de novos mundos.', 'ação, aventura, ficção científica', '2001-05-12'),
      ('l1zx7plmnqWEtyu', 'O Guardião', 'cover/o-guardiao-capa.jfif', 'Um herói improvável protege sua cidade.', 'ação, fantasia', '2013-01-19'),
      ('c7pl0qwexrMNzty', 'O Último Samurai', 'cover/O-Ultimo-Samurai-filme.webp', 'Um guerreiro luta por honra e tradição.', 'ação, drama, histórico', '2004-07-15'),
      ('d8mn2aslkjQWeop', 'Coração Selvagem', NULL, 'Romance proibido em meio à selva.', 'romance, aventura', '2005-02-20'),
      ('e1zx9qplokMNtyu', 'Cidade Perdida', NULL, 'Exploradores descobrem segredos enterrados.', 'aventura, mistério', '2006-08-09'),
      ('f4as8mnqweRTyop', 'O Código Oculto', NULL, 'Um enigma que pode mudar o mundo.', 'suspense, mistério', '2007-11-22'),
      ('q6pl2mnqweRTyop', 'Mar Azul', 'cover/o-mar-azul-capa.webp', 'História emocionante no fundo do mar.', 'aventura, drama', '2018-03-30'),
      ('r7zx3plmnqWEtyu', 'A Lenda do Dragão', NULL, 'Fantasia épica com criaturas mágicas.', 'fantasia, aventura', '2019-12-12'),
      ('p5mn1qweplOKtyu', 'O Último Herói', 'cover/o-ultimo-heroi.jpg', 'Um guerreiro enfrenta seu destino.', 'ação, aventura', '2017-07-21'),
      ('g5pl2mnxqwERtyu', 'Além do Horizonte', NULL, 'História de superação e esperança.', 'drama, aventura', '2008-03-18'),
      ('h6mn3qweplOKtyu', 'Guerra das Estrelas', NULL, 'Conflito épico entre galáxias.', 'ação, ficção científica', '2009-12-10'),
      ('i7zx4plmnqWEtyu', 'O Segredo da Floresta', NULL, 'Mistérios ocultos em uma floresta antiga.', 'aventura, fantasia', '2010-06-25'),
      ('j8mn5qweplOKtyu', 'Destino Cruel', NULL, 'Drama intenso sobre escolhas difíceis.', 'drama', '2011-09-14'),
      ('k9pl6mnqweRTyop', 'Corrida Mortal', 'cover/corrida-mortal.jpg', 'Competição perigosa em alta velocidade.', 'ação, esportes', '2012-04-07'),
      ('b9xk3plmnsTYqwe', 'Sombras da Noite', NULL, 'Um suspense sombrio em uma cidade misteriosa.', 'suspense, terror', '2003-10-31'),
      ('m2mn8qweplOKtyu', 'Amor em Paris', NULL, 'Romance leve ambientado na França.', 'romance, comédia', '2014-02-14'),
      ('n3pl9mnqweRTyop', 'O Labirinto', NULL, 'Jovens presos em um enigma mortal.', 'aventura, ficção científica', '2015-09-10'),
      ('o4zx0plmnqWEtyu', 'Sombras do Passado', null, 'Segredos antigos voltam à tona.', 'suspense, drama', '2016-11-05'),
      ('s8mn4qweplOKtyu', 'O Julgamento', NULL, 'Drama jurídico cheio de tensão.', 'drama, suspense', '2020-05-17'),
      ('t9pl5mnqweRTyop', 'Fuga Impossível', NULL, 'Um grupo tenta escapar de uma prisão.', 'ação, suspense', '2021-08-23'),
      ('u1zx6plmnqWEtyu', 'O Encontro', NULL, 'Romance inesperado entre desconhecidos.', 'romance, drama', '2022-02-11'),
      ('v2mn7qweplOKtyu', 'Planeta Vermelho', 'cover/planeta-vermelho-1920x1080.jpg', 'Exploração em Marte com desafios extremos.', 'ficção científica, aventura', '2023-04-28'),
      ('w3pl8mnqweRTyop', 'O Mistério do Relógio', NULL, 'Um objeto antigo guarda segredos.', 'mistério, fantasia', '2024-07-09'),
      ('x4zx9plmnqWEtyu', 'Caçada Mortal', NULL, 'Um assassino é perseguido sem descanso.', 'ação, suspense', '2002-01-15'),
      ('y5mn0qweplOKtyu', 'O Portal', NULL, 'Uma passagem para outro mundo.', 'fantasia, aventura', '2003-06-27'),
      ('z6pl1mnqweRTyop', 'Sombras Urbanas', NULL, 'Mistério em uma metrópole moderna.', 'suspense, policial', '2004-09-18'),
      ('a7zx2plmnqWEtyu', 'O Último Desejo', NULL, 'Drama sobre esperança e despedida.', 'drama', '2005-12-01'),
      ('b8mn3qweplOKtyu', 'Corrida Contra o Tempo', NULL, 'Heróis precisam salvar o mundo rápido.', 'ação, ficção científica', '2006-07-22'),
      ('c9pl4mnqweRTyop', 'A Ilha Misteriosa', NULL, 'Exploração em uma ilha cheia de segredos.', 'aventura, mistério', '2007-10-05'),
      ('d1zx5plmnqWEtyu', 'O Último Guardião', NULL, 'Fantasia épica com batalhas mágicas.', 'fantasia, ação', '2008-03-11'),
      ('e2mn6qweplOKtyu', 'Amor e Guerra', NULL, 'Romance em tempos de conflito.', 'romance, drama', '2009-11-29'),
      ('f3pl7mnqweRTyop', 'O Enigma', NULL, 'Mistério que desafia a mente.', 'mistério, suspense', '2010-08-14'),
      ('g4zx8plmnqWEtyu', 'Sombras do Futuro', NULL, 'Ficção científica sobre o destino humano.', 'ficção científica, ação', '2011-05-03'),
      ('h5mn9qweplOKtyu', 'O Último Refúgio', NULL, 'Drama intenso sobre sobrevivência.', 'drama, suspense', '2012-09-25'),
      ('i6pl0mnqweRTyop', 'Caçadores de Tesouros', NULL, 'Aventura em busca de riquezas perdidas.', 'aventura, ação', '2013-04-19'),
      ('j7zx1plmnqWEtyu', 'O Segredo do Lago', NULL, 'Mistério em uma pequena cidade.', 'mistério, drama', '2014-07-30'),
      ('k8mn2qweplOKtyu', 'Sombras e Luz', NULL, 'História sobre escolhas e redenção.', 'drama, fantasia', '2015-12-08'),
      ('l9pl3mnqweRTyop', 'O Último Portal', NULL, 'Fantasia épica com mundos paralelos.', 'fantasia, aventura', '2016-06-16'),
      ('m1zx4plmnqWEtyu', 'Destino Final', NULL, 'Suspense sobre o inevitável.', 'suspense, terror', '2017-10-27');

      update movies SET cover_path = 'cover/image-EXAMPLE.jfif'
      where cover_path is null;
      
      """;



   }
}
