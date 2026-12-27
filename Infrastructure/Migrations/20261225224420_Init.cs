using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class Init : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "testrsch");

            migrationBuilder.CreateTable(
                name: "Тарифы",
                schema: "testrsch",
                columns: table => new
                {
                    ИдТарифа = table.Column<int>(name: "Ид Тарифа", type: "integer", nullable: false),
                    Ставка = table.Column<decimal>(type: "numeric(12,2)", precision: 12, scale: 2, nullable: false),
                    ТипТарифа = table.Column<int>(name: "Тип Тарифа", type: "integer", nullable: false),
                    Описание = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Тарифы", x => x.ИдТарифа);
                });

            migrationBuilder.CreateTable(
                name: "Тип Лицевого",
                schema: "testrsch",
                columns: table => new
                {
                    ИдТипа = table.Column<int>(name: "Ид Типа", type: "integer", nullable: false),
                    Описание = table.Column<string>(type: "text", nullable: true),
                    Тип = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Тип Лицевого", x => x.ИдТипа);
                });

            migrationBuilder.CreateTable(
                name: "Лицевые Счета",
                schema: "testrsch",
                columns: table => new
                {
                    ИдЛицевого = table.Column<int>(name: "Ид Лицевого", type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    НомерЛицевого = table.Column<Guid>(name: "Номер Лицевого", type: "uuid", nullable: false),
                    Адрес = table.Column<string>(type: "text", nullable: true),
                    ТипЛицевого = table.Column<int>(name: "Тип Лицевого", type: "integer", nullable: false),
                    ИдЛицевогоДома = table.Column<int>(name: "Ид Лицевого Дома", type: "integer", nullable: true),
                    ИдТарифа = table.Column<int>(name: "Ид Тарифа", type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Лицевые Счета", x => x.ИдЛицевого);
                    table.ForeignKey(
                        name: "FK_Лицевые Счета_Лицевые Счета_Ид Лицевого Дома",
                        column: x => x.ИдЛицевогоДома,
                        principalSchema: "testrsch",
                        principalTable: "Лицевые Счета",
                        principalColumn: "Ид Лицевого",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Лицевые Счета_Тарифы_Ид Тарифа",
                        column: x => x.ИдТарифа,
                        principalSchema: "testrsch",
                        principalTable: "Тарифы",
                        principalColumn: "Ид Тарифа",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Лицевые Счета_Тип Лицевого_Тип Лицевого",
                        column: x => x.ТипЛицевого,
                        principalSchema: "testrsch",
                        principalTable: "Тип Лицевого",
                        principalColumn: "Ид Типа",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Показания",
                schema: "testrsch",
                columns: table => new
                {
                    ИдПоказания = table.Column<int>(name: "Ид Показания", type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ИдЛицевого = table.Column<int>(name: "Ид Лицевого", type: "integer", nullable: false),
                    Дата = table.Column<DateOnly>(type: "date", nullable: false),
                    Показания = table.Column<decimal>(type: "numeric(15,4)", precision: 15, scale: 4, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Показания", x => x.ИдПоказания);
                    table.ForeignKey(
                        name: "FK_Показания_Лицевые Счета_Ид Лицевого",
                        column: x => x.ИдЛицевого,
                        principalSchema: "testrsch",
                        principalTable: "Лицевые Счета",
                        principalColumn: "Ид Лицевого",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Лицевые Счета_Ид Лицевого Дома",
                schema: "testrsch",
                table: "Лицевые Счета",
                column: "Ид Лицевого Дома");

            migrationBuilder.CreateIndex(
                name: "IX_Лицевые Счета_Ид Тарифа",
                schema: "testrsch",
                table: "Лицевые Счета",
                column: "Ид Тарифа");

            migrationBuilder.CreateIndex(
                name: "IX_Лицевые Счета_Номер Лицевого",
                schema: "testrsch",
                table: "Лицевые Счета",
                column: "Номер Лицевого",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Лицевые Счета_Тип Лицевого",
                schema: "testrsch",
                table: "Лицевые Счета",
                column: "Тип Лицевого");

            migrationBuilder.CreateIndex(
                name: "IX_Показания_Ид Лицевого",
                schema: "testrsch",
                table: "Показания",
                column: "Ид Лицевого");
            migrationBuilder.Sql("""
                INSERT INTO testrsch."Тип Лицевого" ("Ид Типа", "Тип", "Описание") VALUES
                    (0, 'дом',      'Для общедомового счетчика'),
                    (1, 'квартира', 'Для ИПУ');

                INSERT INTO testrsch."Тарифы" ("Ид Тарифа", "Тип Тарифа", "Ставка", "Описание") VALUES
                    (0, 0, 6.30, 'тариф для жителей без электроплит');

                INSERT INTO testrsch."Лицевые Счета" ("Номер Лицевого", "Адрес", "Тип Лицевого", "Ид Лицевого Дома", "Ид Тарифа") VALUES
                    ('3f2a9c14-7b8e-4d51-9a2f-6c0e1d8b4a77'::uuid, 'ул. Ленина, 1',  0, NULL, 0),
                    ('b81d4e02-95c3-4f7a-8e16-2d9a53cb0f41'::uuid, 'ул. Ленина, 2',  0, NULL, 0),
                    ('c07e6a53-1d24-4b98-b3f0-8a5e7c219d63'::uuid, 'ул. Пушкина, 1', 0, NULL, 0),
                    ('5a93f8d1-6e07-4c2b-91d4-0f7b3ea85c29'::uuid, 'ул. Пушкина, 2', 0, NULL, 0),
                    ('e24b17ca-83f5-4a06-9d72-5b1c8ef043ad'::uuid, 'ул. Чехова, 1',  0, NULL, 0);

                DROP TABLE IF EXISTS tmp_kvartiry_csv;

                CREATE TEMP TABLE tmp_kvartiry_csv (
                    "Адрес Дома"     TEXT             NOT NULL,
                    "Квартира"       INTEGER          NOT NULL,
                    "Номер Лицевого" UUID             NOT NULL DEFAULT gen_random_uuid(),
                    "Показания"      NUMERIC(15, 4)[] NOT NULL,
                    PRIMARY KEY ("Адрес Дома", "Квартира")
                );

                INSERT INTO tmp_kvartiry_csv ("Адрес Дома", "Квартира", "Показания") VALUES
                    ('ул. Ленина, 1',  1, ARRAY[234, 348, 433, 521, 568, 701, 792, 932, 1035]),
                    ('ул. Ленина, 1',  2, ARRAY[190, 337, 424, 450, 593, 674, 797, 934,  979]),
                    ('ул. Ленина, 1',  3, ARRAY[170, 307, 428, 465, 622, 693, 788, 928, 1047]),
                    ('ул. Ленина, 1',  4, ARRAY[182, 250, 430, 450, 614, 683, 778, 918,  952]),
                    ('ул. Ленина, 1',  5, ARRAY[242, 346, 361, 522, 577, 696, 821, 909,  984]),
                    ('ул. Ленина, 2',  1, ARRAY[234, 348, 433, 521, 568, 701, 792, 932, 1035]),
                    ('ул. Ленина, 2',  2, ARRAY[169, 327, 424, 509, 634, 666, 844, 859, 1000]),
                    ('ул. Ленина, 2',  3, ARRAY[217, 272, 443, 539, 561, 689, 813, 908,  976]),
                    ('ул. Ленина, 2',  4, ARRAY[237, 292, 416, 517, 608, 667, 767, 863,  968]),
                    ('ул. Ленина, 2',  5, ARRAY[209, 307, 450, 478, 630, 719, 793, 948, 1017]),
                    ('ул. Ленина, 2',  6, ARRAY[197, 321, 373, 507, 574, 693, 839, 910, 1038]),
                    ('ул. Ленина, 2',  7, ARRAY[242, 340, 379, 547, 597, 668, 833, 854, 1035]),
                    ('ул. Пушкина, 1', 1, ARRAY[211, 254, 373, 494, 646, 735, 750, 914,  983]),
                    ('ул. Пушкина, 1', 2, ARRAY[237, 307, 399, 522, 555, 741, 803, 870,  983]),
                    ('ул. Пушкина, 1', 3, ARRAY[195, 277, 440, 495, 579, 701, 752, 917, 1045]),
                    ('ул. Пушкина, 1', 4, ARRAY[175, 297, 408, 468, 593, 651, 838, 859,  994]),
                    ('ул. Пушкина, 2', 1, ARRAY[235, 260, 404, 521, 619, 681, 816, 934, 1025]),
                    ('ул. Пушкина, 2', 2, ARRAY[196, 251, 370, 506, 625, 731, 819, 931,  969]),
                    ('ул. Пушкина, 2', 3, ARRAY[204, 251, 353, 498, 551, 718, 767, 898,  961]),
                    ('ул. Пушкина, 2', 4, ARRAY[230, 326, 360, 451, 566, 749, 822, 871,  976]),
                    ('ул. Пушкина, 2', 5, ARRAY[185, 322, 411, 492, 551, 709, 769, 941, 1020]),
                    ('ул. Пушкина, 2', 6, ARRAY[230, 317, 392, 465, 573, 733, 815, 935,  968]),
                    ('ул. Пушкина, 2', 7, ARRAY[179, 348, 384, 509, 610, 650, 837, 925,  960]),
                    ('ул. Пушкина, 2', 8, ARRAY[234, 254, 420, 548, 648, 689, 843, 917,  983]),
                    ('ул. Пушкина, 2', 9, ARRAY[224, 280, 377, 519, 594, 723, 754, 875,  979]),
                    ('ул. Чехова, 1',  1, ARRAY[175, 308, 433, 521, 628, 676, 779, 909, 1039]),
                    ('ул. Чехова, 1',  2, ARRAY[221, 278, 405, 472, 555, 704, 833, 914,  968]),
                    ('ул. Чехова, 1',  3, ARRAY[189, 283, 450, 542, 650, 712, 766, 888,  966]),
                    ('ул. Чехова, 1',  4, ARRAY[186, 262, 360, 495, 638, 702, 756, 938,  955]),
                    ('ул. Чехова, 1',  5, ARRAY[191, 328, 363, 461, 581, 706, 844, 856,  993]),
                    ('ул. Чехова, 1',  6, ARRAY[250, 271, 395, 456, 649, 714, 812, 937, 1005]),
                    ('ул. Чехова, 1',  7, ARRAY[208, 326, 401, 532, 590, 731, 821, 923,  991]);

                INSERT INTO testrsch."Лицевые Счета"
                    ("Номер Лицевого", "Адрес", "Тип Лицевого", "Ид Лицевого Дома", "Ид Тарифа")
                SELECT k."Номер Лицевого",
                       k."Адрес Дома" || ', кв. ' || k."Квартира",
                       1,
                       d."Ид Лицевого",
                       d."Ид Тарифа"
                FROM tmp_kvartiry_csv k
                JOIN testrsch."Лицевые Счета" d
                      ON d."Адрес"       = k."Адрес Дома"
                     AND d."Тип Лицевого" = 0
                ORDER BY k."Адрес Дома", k."Квартира";

                INSERT INTO testrsch."Показания" ("Ид Лицевого", "Дата", "Показания")
                SELECT ls."Ид Лицевого", p.dt, p.val
                FROM tmp_kvartiry_csv k
                JOIN testrsch."Лицевые Счета" ls
                      ON ls."Номер Лицевого" = k."Номер Лицевого"
                CROSS JOIN LATERAL unnest(
                    ARRAY['2026-02-10', '2026-03-10', '2026-04-10',
                          '2026-05-10', '2026-06-10', '2026-07-10',
                          '2026-08-10', '2026-09-10', '2026-10-10']::date[],
                    k."Показания"
                ) AS p(dt, val)
                ORDER BY ls."Ид Лицевого", p.dt;

                DROP TABLE tmp_kvartiry_csv;

                WITH totalHouses AS
                (
                    SELECT d."Ид Лицевого" AS "Ид Лицевого",
                           d."Адрес"       AS "Дом",
                           p."Дата",
                           SUM(p."Показания") + (100 + floor(random() * 101)::int) AS "Показания"
                    FROM testrsch."Лицевые Счета" d
                    JOIN testrsch."Лицевые Счета" k ON k."Ид Лицевого Дома" = d."Ид Лицевого"
                    JOIN testrsch."Показания"     p ON p."Ид Лицевого"      = k."Ид Лицевого"
                    WHERE d."Тип Лицевого" = 0
                    GROUP BY d."Ид Лицевого", d."Адрес", p."Дата"
                    ORDER BY d."Адрес", p."Дата"
                )
                INSERT INTO testrsch."Показания" ("Ид Лицевого", "Дата", "Показания")
                SELECT "Ид Лицевого", "Дата", "Показания"
                FROM totalHouses
                ORDER BY "Ид Лицевого", "Дата";
                """);

            migrationBuilder.Sql("""
                CREATE OR REPLACE FUNCTION testrsch.get_utility_cost_for_apartment(
                    p_account_id INT,
                    p_start_date DATE,
                    p_end_date   DATE
                ) RETURNS NUMERIC(18,2)
                LANGUAGE sql STABLE AS $$
                  SELECT (er."Показания" - sr."Показания") * t."Ставка"
                  FROM testrsch."Лицевые Счета" a
                  JOIN testrsch."Показания" sr
                      ON sr."Ид Лицевого" = a."Ид Лицевого"
                     AND sr."Дата" = p_start_date
                  JOIN testrsch."Показания" er
                      ON er."Ид Лицевого" = a."Ид Лицевого"
                     AND er."Дата" = p_end_date
                  JOIN testrsch."Тарифы" t
                      ON t."Ид Тарифа" = a."Ид Тарифа"
                  WHERE a."Ид Лицевого" = p_account_id;
                $$;
                """);

            migrationBuilder.Sql("""
                CREATE OR REPLACE FUNCTION testrsch.get_account_cost_for_house(
                    p_house_id INT,
                    p_start DATE,
                    p_end DATE
                ) RETURNS NUMERIC
                LANGUAGE sql AS $$
                  SELECT SUM((er."Показания" - sr."Показания") * t."Ставка")
                  FROM testrsch."Лицевые Счета" a
                  JOIN testrsch."Показания" sr
                      ON sr."Ид Лицевого" = a."Ид Лицевого"
                     AND sr."Дата" = p_start
                  JOIN testrsch."Показания" er
                      ON er."Ид Лицевого" = a."Ид Лицевого"
                     AND er."Дата" = p_end
                  JOIN testrsch."Тарифы" t ON t."Ид Тарифа" = a."Ид Тарифа"
                  WHERE a."Ид Лицевого Дома" = p_house_id
                    AND a."Тип Лицевого" = 1;
                $$;
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DROP SCHEMA IF EXISTS testrsch CASCADE;");
        }
    }
}
