-- Vendinha - schema do banco (SQLite)
--
-- A API e o Desktop executam este script sozinhos ao iniciar e criam o arquivo
-- vendinha.db (pasta do usuário, ver README). Para rodar manualmente:
--     sqlite3 vendinha.db < script.sql

PRAGMA foreign_keys = ON;

CREATE TABLE IF NOT EXISTS clientes (
    id             INTEGER PRIMARY KEY AUTOINCREMENT,
    nomecompleto   TEXT NOT NULL,
    cpf            TEXT NOT NULL UNIQUE,  -- somente números; não pode haver CPF duplicado
    datanascimento TEXT NOT NULL,
    email          TEXT NULL
);

CREATE TABLE IF NOT EXISTS dividas (
    id            INTEGER PRIMARY KEY AUTOINCREMENT,
    clienteid     INTEGER NOT NULL,
    valor         TEXT    NOT NULL CHECK (CAST(valor AS REAL) > 0),
    paga          INTEGER NOT NULL DEFAULT 0,
    datacriacao   TEXT    NOT NULL,
    datapagamento TEXT    NULL,
    FOREIGN KEY (clienteid) REFERENCES clientes (id) ON DELETE CASCADE
);

CREATE INDEX IF NOT EXISTS ix_dividas_clienteid ON dividas (clienteid);

-- um cliente só pode ter uma dívida em aberto
CREATE UNIQUE INDEX IF NOT EXISTS ux_dividas_cliente_em_aberto
    ON dividas (clienteid) WHERE paga = 0;
