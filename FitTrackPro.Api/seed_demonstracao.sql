-- ============================================
-- SCRIPT DE CARGA PARA DEMONSTRAÇÃO (HÍBRIDO)
-- Este script assume que o Admin (ID 1), Planos (IDs 1-3) e Exercícios (IDs 1-5) 
-- já foram criados pelo Seed do C# (Entity Framework).
-- ============================================
USE FitTrackProDb;
GO

-- 1. USUÁRIOS COMPLEMENTARES (A partir do ID 2)
SET IDENTITY_INSERT Usuarios ON;
INSERT INTO Usuarios (Id, Nome, Email, SenhaHash, CPF, DataNascimento, DataCadastro, Ativo) VALUES 
(2, 'Professor Avaliador', 'professor@unitins.br', 'admin123', '999.888.777-66', '1980-01-01', GETDATE(), 1),
(3, 'Carlos Silva (Personal)', 'carlos@fittrack.com', 'admin123', '444.555.666-77', '1990-05-20', GETDATE(), 1),
(4, 'Ana Beatriz (Aluna)', 'ana@email.com', 'admin123', '123.456.789-00', '1998-08-15', GETDATE(), 1);
SET IDENTITY_INSERT Usuarios OFF;

-- 2. PERFIS DE ACESSO
-- Personal Trainer (Vinculado ao Usuario ID 3)
SET IDENTITY_INSERT Personais ON;
INSERT INTO Personais (Id, UsuarioId, CREF, Especialidade) VALUES 
(1, 3, '12345-G/TO', 'Hipertrofia e Emagrecimento');
SET IDENTITY_INSERT Personais OFF;

-- Alunos (Vinculados aos Usuarios ID 4 e 2)
SET IDENTITY_INSERT Alunos ON;
INSERT INTO Alunos (Id, UsuarioId, Telefone, ContatoEmergencia, ObjetivoPrincipal) VALUES 
(1, 4, '(63) 98888-7777', '(63) 99999-0000', 'Ganho de Massa Muscular'),
(2, 2, '(63) 97777-6666', '(63) 98888-1111', 'Condicionamento Físico');
SET IDENTITY_INSERT Alunos OFF;

-- 3. INFRAESTRUTURA (Endereços e Unidades)
SET IDENTITY_INSERT Enderecos ON;
INSERT INTO Enderecos (Id, UsuarioId, CEP, Logradouro, Numero, Bairro, Cidade, Estado) VALUES 
(1, 1, '77000-000', 'Avenida Teotônio Segurado', 'S/N', 'Plano Diretor Sul', 'Palmas', 'TO');
SET IDENTITY_INSERT Enderecos OFF;

SET IDENTITY_INSERT Unidades ON;
INSERT INTO Unidades (Id, Nome, CNPJ, EnderecoId) VALUES 
(1, 'FitTrack Pro - Matriz Palmas', '12.345.678/0001-90', 1);
SET IDENTITY_INSERT Unidades OFF;

-- 4. MATRÍCULAS (Vinculando a Aluna Ana ao Plano Anual que já existe no C#)
SET IDENTITY_INSERT Matriculas ON;
INSERT INTO Matriculas (Id, AlunoId, PlanoId, UnidadeId, DataInicio, Status) VALUES 
(1, 1, 3, 1, GETDATE(), 'Ativa');
SET IDENTITY_INSERT Matriculas OFF;

-- 5. AVALIAÇÕES FÍSICAS
SET IDENTITY_INSERT AvaliacoesFisicas ON;
INSERT INTO AvaliacoesFisicas (Id, AlunoId, PersonalId, DataAvaliacao, Peso, PercentualGordura) VALUES 
(1, 1, 1, GETDATE(), 65.50, 22.50);
SET IDENTITY_INSERT AvaliacoesFisicas OFF;