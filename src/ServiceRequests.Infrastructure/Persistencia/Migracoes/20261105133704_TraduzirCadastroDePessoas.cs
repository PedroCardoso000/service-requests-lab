using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ServiceRequests.Infrastructure.Persistencia.Migracoes;

public partial class TraduzirCadastroDePessoas : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        // Renomear preserva os cadastros, datas e versões existentes.
        migrationBuilder.DropIndex(name: "IX_People_CreatedAt_Id", table: "People");
        migrationBuilder.RenameTable(name: "People", newName: "Pessoas");
        migrationBuilder.RenameColumn(name: "Name", table: "Pessoas", newName: "Nome");
        migrationBuilder.RenameColumn(name: "CreatedAt", table: "Pessoas", newName: "DataCriacao");
        migrationBuilder.RenameColumn(name: "Version", table: "Pessoas", newName: "Versao");
        migrationBuilder.CreateIndex(name: "IX_Pessoas_DataCriacao_Id", table: "Pessoas", columns: new[] { "DataCriacao", "Id" });
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropIndex(name: "IX_Pessoas_DataCriacao_Id", table: "Pessoas");
        migrationBuilder.RenameColumn(name: "Nome", table: "Pessoas", newName: "Name");
        migrationBuilder.RenameColumn(name: "DataCriacao", table: "Pessoas", newName: "CreatedAt");
        migrationBuilder.RenameColumn(name: "Versao", table: "Pessoas", newName: "Version");
        migrationBuilder.RenameTable(name: "Pessoas", newName: "People");
        migrationBuilder.CreateIndex(name: "IX_People_CreatedAt_Id", table: "People", columns: new[] { "CreatedAt", "Id" });
    }
}
