/*
 * Fiz um sistema de níveis e patentes (Gamificação): A cada 1.000 pontos acumulados, o usuário sobe de nível
 * e desbloqueia novos títulos espirituais e épicos (ex: "Aprendiz da Jornada", "Guardião dos Hábitos", "Mestre das Escrituras").
 * Coloquei um novo tipo de meta - "MetaNegativa": Permite rastrear maus hábitos que o usuário deseja abandonar. Se registrar
 * que caiu no mau hábito, perde pontos. E também coloquei celebrações visuais no console ao subir de nível ou concluir metas bônus.
 */

using System;

namespace ProgramaMetasEternas
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            GerenciadorDeMetas gerenciador = new GerenciadorDeMetas();
            gerenciador.Iniciar();
        }
    }
}