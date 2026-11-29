using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AutoService.Infrastructure.PostgreSQL.Migrations
{
    /// <inheritdoc />
    public partial class SnakeCaseNaming : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_cars_clients_ClientId",
                table: "cars");

            migrationBuilder.DropForeignKey(
                name: "FK_orders_cars_CarId",
                table: "orders");

            migrationBuilder.DropForeignKey(
                name: "FK_orders_clients_ClientId",
                table: "orders");

            migrationBuilder.DropForeignKey(
                name: "FK_orders_mechanics_MechanicId",
                table: "orders");

            migrationBuilder.RenameColumn(
                name: "Price",
                table: "work_types",
                newName: "price");

            migrationBuilder.RenameColumn(
                name: "Name",
                table: "work_types",
                newName: "name");

            migrationBuilder.RenameColumn(
                name: "Duration",
                table: "work_types",
                newName: "duration");

            migrationBuilder.RenameColumn(
                name: "Category",
                table: "work_types",
                newName: "category");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "work_types",
                newName: "id");

            migrationBuilder.RenameColumn(
                name: "Username",
                table: "users",
                newName: "username");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "users",
                newName: "id");

            migrationBuilder.RenameColumn(
                name: "PasswordHash",
                table: "users",
                newName: "password_hash");

            migrationBuilder.RenameIndex(
                name: "IX_users_Username",
                table: "users",
                newName: "IX_users_username");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "orders",
                newName: "id");

            migrationBuilder.RenameColumn(
                name: "MechanicId",
                table: "orders",
                newName: "mechanic_id");

            migrationBuilder.RenameColumn(
                name: "IssuedAt",
                table: "orders",
                newName: "issued_at");

            migrationBuilder.RenameColumn(
                name: "ClientId",
                table: "orders",
                newName: "client_id");

            migrationBuilder.RenameColumn(
                name: "CarId",
                table: "orders",
                newName: "car_id");

            migrationBuilder.RenameColumn(
                name: "AcceptedAt",
                table: "orders",
                newName: "accepted_at");

            migrationBuilder.RenameIndex(
                name: "IX_orders_MechanicId",
                table: "orders",
                newName: "IX_orders_mechanic_id");

            migrationBuilder.RenameIndex(
                name: "IX_orders_ClientId",
                table: "orders",
                newName: "IX_orders_client_id");

            migrationBuilder.RenameIndex(
                name: "IX_orders_CarId",
                table: "orders",
                newName: "IX_orders_car_id");

            migrationBuilder.RenameColumn(
                name: "Specialization",
                table: "mechanics",
                newName: "specialization");

            migrationBuilder.RenameColumn(
                name: "Passport",
                table: "mechanics",
                newName: "passport");

            migrationBuilder.RenameColumn(
                name: "Experience",
                table: "mechanics",
                newName: "experience");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "mechanics",
                newName: "id");

            migrationBuilder.RenameColumn(
                name: "FullName",
                table: "mechanics",
                newName: "full_name");

            migrationBuilder.RenameIndex(
                name: "IX_mechanics_Passport",
                table: "mechanics",
                newName: "IX_mechanics_passport");

            migrationBuilder.RenameColumn(
                name: "Phone",
                table: "clients",
                newName: "phone");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "clients",
                newName: "id");

            migrationBuilder.RenameColumn(
                name: "FullName",
                table: "clients",
                newName: "full_name");

            migrationBuilder.RenameIndex(
                name: "IX_clients_Phone",
                table: "clients",
                newName: "IX_clients_phone");

            migrationBuilder.RenameColumn(
                name: "Year",
                table: "cars",
                newName: "year");

            migrationBuilder.RenameColumn(
                name: "Model",
                table: "cars",
                newName: "model");

            migrationBuilder.RenameColumn(
                name: "Brand",
                table: "cars",
                newName: "brand");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "cars",
                newName: "id");

            migrationBuilder.RenameColumn(
                name: "LicensePlate",
                table: "cars",
                newName: "license_plate");

            migrationBuilder.RenameColumn(
                name: "ClientId",
                table: "cars",
                newName: "client_id");

            migrationBuilder.RenameIndex(
                name: "IX_cars_LicensePlate",
                table: "cars",
                newName: "IX_cars_license_plate");

            migrationBuilder.RenameIndex(
                name: "IX_cars_ClientId",
                table: "cars",
                newName: "IX_cars_client_id");

            migrationBuilder.AddForeignKey(
                name: "FK_cars_clients_client_id",
                table: "cars",
                column: "client_id",
                principalTable: "clients",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_orders_cars_car_id",
                table: "orders",
                column: "car_id",
                principalTable: "cars",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_orders_clients_client_id",
                table: "orders",
                column: "client_id",
                principalTable: "clients",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_orders_mechanics_mechanic_id",
                table: "orders",
                column: "mechanic_id",
                principalTable: "mechanics",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_cars_clients_client_id",
                table: "cars");

            migrationBuilder.DropForeignKey(
                name: "FK_orders_cars_car_id",
                table: "orders");

            migrationBuilder.DropForeignKey(
                name: "FK_orders_clients_client_id",
                table: "orders");

            migrationBuilder.DropForeignKey(
                name: "FK_orders_mechanics_mechanic_id",
                table: "orders");

            migrationBuilder.RenameColumn(
                name: "price",
                table: "work_types",
                newName: "Price");

            migrationBuilder.RenameColumn(
                name: "name",
                table: "work_types",
                newName: "Name");

            migrationBuilder.RenameColumn(
                name: "duration",
                table: "work_types",
                newName: "Duration");

            migrationBuilder.RenameColumn(
                name: "category",
                table: "work_types",
                newName: "Category");

            migrationBuilder.RenameColumn(
                name: "id",
                table: "work_types",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "username",
                table: "users",
                newName: "Username");

            migrationBuilder.RenameColumn(
                name: "id",
                table: "users",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "password_hash",
                table: "users",
                newName: "PasswordHash");

            migrationBuilder.RenameIndex(
                name: "IX_users_username",
                table: "users",
                newName: "IX_users_Username");

            migrationBuilder.RenameColumn(
                name: "id",
                table: "orders",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "mechanic_id",
                table: "orders",
                newName: "MechanicId");

            migrationBuilder.RenameColumn(
                name: "issued_at",
                table: "orders",
                newName: "IssuedAt");

            migrationBuilder.RenameColumn(
                name: "client_id",
                table: "orders",
                newName: "ClientId");

            migrationBuilder.RenameColumn(
                name: "car_id",
                table: "orders",
                newName: "CarId");

            migrationBuilder.RenameColumn(
                name: "accepted_at",
                table: "orders",
                newName: "AcceptedAt");

            migrationBuilder.RenameIndex(
                name: "IX_orders_mechanic_id",
                table: "orders",
                newName: "IX_orders_MechanicId");

            migrationBuilder.RenameIndex(
                name: "IX_orders_client_id",
                table: "orders",
                newName: "IX_orders_ClientId");

            migrationBuilder.RenameIndex(
                name: "IX_orders_car_id",
                table: "orders",
                newName: "IX_orders_CarId");

            migrationBuilder.RenameColumn(
                name: "specialization",
                table: "mechanics",
                newName: "Specialization");

            migrationBuilder.RenameColumn(
                name: "passport",
                table: "mechanics",
                newName: "Passport");

            migrationBuilder.RenameColumn(
                name: "experience",
                table: "mechanics",
                newName: "Experience");

            migrationBuilder.RenameColumn(
                name: "id",
                table: "mechanics",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "full_name",
                table: "mechanics",
                newName: "FullName");

            migrationBuilder.RenameIndex(
                name: "IX_mechanics_passport",
                table: "mechanics",
                newName: "IX_mechanics_Passport");

            migrationBuilder.RenameColumn(
                name: "phone",
                table: "clients",
                newName: "Phone");

            migrationBuilder.RenameColumn(
                name: "id",
                table: "clients",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "full_name",
                table: "clients",
                newName: "FullName");

            migrationBuilder.RenameIndex(
                name: "IX_clients_phone",
                table: "clients",
                newName: "IX_clients_Phone");

            migrationBuilder.RenameColumn(
                name: "year",
                table: "cars",
                newName: "Year");

            migrationBuilder.RenameColumn(
                name: "model",
                table: "cars",
                newName: "Model");

            migrationBuilder.RenameColumn(
                name: "brand",
                table: "cars",
                newName: "Brand");

            migrationBuilder.RenameColumn(
                name: "id",
                table: "cars",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "license_plate",
                table: "cars",
                newName: "LicensePlate");

            migrationBuilder.RenameColumn(
                name: "client_id",
                table: "cars",
                newName: "ClientId");

            migrationBuilder.RenameIndex(
                name: "IX_cars_license_plate",
                table: "cars",
                newName: "IX_cars_LicensePlate");

            migrationBuilder.RenameIndex(
                name: "IX_cars_client_id",
                table: "cars",
                newName: "IX_cars_ClientId");

            migrationBuilder.AddForeignKey(
                name: "FK_cars_clients_ClientId",
                table: "cars",
                column: "ClientId",
                principalTable: "clients",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_orders_cars_CarId",
                table: "orders",
                column: "CarId",
                principalTable: "cars",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_orders_clients_ClientId",
                table: "orders",
                column: "ClientId",
                principalTable: "clients",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_orders_mechanics_MechanicId",
                table: "orders",
                column: "MechanicId",
                principalTable: "mechanics",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
