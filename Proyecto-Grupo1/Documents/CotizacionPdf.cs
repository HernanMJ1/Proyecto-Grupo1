using System.Globalization;
using Proyecto_Grupo1.Models;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace Proyecto_Grupo1.Documents
{
    // Genera el PDF de una cotización persistida con QuestPDF.
    // Mismo estilo del comprobante SAR: datos del taller, cliente, equipo (opcional),
    // detalle de conceptos, subtotal, ISV 15% y total, con la advertencia de vigencia
    // de 3 días. La cotización NO es una factura fiscal ni genera obligación SAR.
    public class CotizacionPdf
    {
        public ConfiguracionSarViewModel ConfigSar { get; set; } = new();
        public Cotizacion Cotizacion { get; set; } = new();

        public byte[] Generar()
        {
            var cotizacion = Cotizacion;

            return Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(1.5f, Unit.Centimetre);
                    page.DefaultTextStyle(t => t.FontSize(10));

                    page.Header().Element(BarraSuperior);
                    page.Content().Element(Contenido);
                    page.Footer().Element(PiePagina);
                });
            }).GeneratePdf();
        }

        private void BarraSuperior(IContainer container)
        {
            var c = Cotizacion;

            container.Column(col =>
            {
                col.Item().Row(row =>
                {
                    row.RelativeItem().Column(col2 =>
                    {
                        col2.Item().Text(ConfigSar.NombreEmpresa).FontSize(18).Bold();
                        col2.Item().Text("Servicios Técnicos y Reparación de Equipo de Cómputo")
                            .FontSize(9).FontColor(Colors.Grey.Darken1);
                        col2.Item().Text($"RTN: {ConfigSar.RTNEmpresa}")
                            .FontSize(9).FontColor(Colors.Grey.Darken1);
                    });

                    row.RelativeItem().Column(col2 =>
                    {
                        col2.Item().AlignRight().Text("COTIZACIÓN").FontSize(16).Bold();
                        col2.Item().AlignRight().Text(c.NumeroCotizacion).FontSize(11).Bold()
                            .FontColor(Colors.Blue.Darken1);
                        col2.Item().AlignRight().Text($"Fecha: {c.Fecha:dd/MM/yyyy HH:mm}")
                            .FontSize(9).FontColor(Colors.Grey.Darken1);
                        col2.Item().AlignRight().PaddingTop(4)
                            .Background(Colors.Amber.Lighten3)
                            .PaddingHorizontal(6).PaddingVertical(2)
                            .Text("VÁLIDA 3 DÍAS").FontSize(9).Bold();
                    });
                });

                col.Item().PaddingTop(6).LineHorizontal(1).LineColor(Colors.Grey.Lighten2);
            });
        }

        private void Contenido(IContainer container)
        {
            var c = Cotizacion;
            var cliente = c.Cliente;
            var equipo = c.Equipo;

            // "—" únicamente cuando el valor está realmente vacío o no hay cliente.
            static string ValorOTra(string? valor) =>
                string.IsNullOrWhiteSpace(valor) ? "—" : valor.Trim();

            container.PaddingTop(12).Column(col =>
            {
                // Datos del cliente y del equipo (opcional)
                col.Item().Row(row =>
                {
                    row.RelativeItem().PaddingRight(12).Column(clienteCol =>
                    {
                        clienteCol.Item().Text("DATOS DEL CLIENTE")
                            .FontSize(9).Bold().FontColor(Colors.Grey.Darken1);
                        clienteCol.Item().PaddingTop(2).Text(ValorOTra(cliente?.Nombre)).Bold();
                        clienteCol.Item().Text($"Identidad/RTN: {ValorOTra(cliente?.Identidad)}").FontSize(9);
                        clienteCol.Item().Text($"Teléfono: {ValorOTra(cliente?.Telefono)}").FontSize(9);
                        if (cliente != null && !string.IsNullOrWhiteSpace(cliente.Correo))
                            clienteCol.Item().Text($"Correo: {cliente.Correo}").FontSize(9);
                        if (cliente != null && !string.IsNullOrWhiteSpace(cliente.Direccion))
                            clienteCol.Item().Text($"Dirección: {cliente.Direccion}").FontSize(9);
                    });

                    row.RelativeItem().Column(equipoCol =>
                    {
                        equipoCol.Item().Text("EQUIPO")
                            .FontSize(9).Bold().FontColor(Colors.Grey.Darken1);
                        if (equipo != null)
                        {
                            equipoCol.Item().PaddingTop(2)
                                .Text($"Equipo: {equipo.Marca} {equipo.Modelo} ({equipo.NumSerie})").Bold();
                            equipoCol.Item().Text($"Tipo: {equipo.Tipo}").FontSize(9);
                        }
                        else
                        {
                            equipoCol.Item().PaddingTop(2).Text("No especificado en la cotización")
                                .FontSize(9).FontColor(Colors.Grey.Darken1);
                        }
                    });
                });

                // Detalle de conceptos (pueden venir de repuestos o texto libre)
                col.Item().PaddingTop(14).Text("DETALLE DE LA COTIZACIÓN")
                    .FontSize(9).Bold().FontColor(Colors.Grey.Darken1);

                col.Item().PaddingTop(4).Table(tabla =>
                {
                    tabla.ColumnsDefinition(columns =>
                    {
                        columns.RelativeColumn(5);
                        columns.RelativeColumn(1.5f);
                        columns.RelativeColumn(2);
                        columns.RelativeColumn(2);
                    });

                    tabla.Header(h =>
                    {
                        h.Cell().Background(Colors.Grey.Lighten3).Padding(6).Text("Descripción").Bold();
                        h.Cell().Background(Colors.Grey.Lighten3).Padding(6).AlignRight().Text("Cantidad").Bold();
                        h.Cell().Background(Colors.Grey.Lighten3).Padding(6).AlignRight().Text("Precio unitario").Bold();
                        h.Cell().Background(Colors.Grey.Lighten3).Padding(6).AlignRight().Text("Importe").Bold();
                    });

                    foreach (var linea in c.Detalles)
                    {
                        tabla.Cell().Padding(6).Text(linea.Descripcion);
                        tabla.Cell().Padding(6).AlignRight()
                            .Text(linea.Cantidad.ToString(CultureInfo.InvariantCulture));
                        tabla.Cell().Padding(6).AlignRight().Text(FormatoMoneda(linea.PrecioUnitario));
                        tabla.Cell().Padding(6).AlignRight().Text(FormatoMoneda(linea.Importe));
                    }
                });

                // Totales: mismo cálculo de facturación (subtotal + ISV 15%)
                col.Item().PaddingTop(10).AlignRight().Width(250).Table(tabla =>
                {
                    tabla.ColumnsDefinition(columns =>
                    {
                        columns.RelativeColumn(1);
                        columns.RelativeColumn(1);
                    });

                    tabla.Cell().Padding(3).AlignRight().Text("Subtotal");
                    tabla.Cell().Padding(3).AlignRight().Text(FormatoMoneda(c.Subtotal));

                    tabla.Cell().Padding(3).AlignRight().Text("ISV (15%)");
                    tabla.Cell().Padding(3).AlignRight().Text(FormatoMoneda(c.Impuesto));

                    tabla.Cell().Background(Colors.Grey.Lighten3).Padding(5).AlignRight()
                        .Text("TOTAL A PAGAR").Bold();
                    tabla.Cell().Background(Colors.Grey.Lighten3).Padding(5).AlignRight()
                        .Text(FormatoMoneda(c.Total)).Bold().FontSize(12);
                });

                // Vigencia de la cotización: 3 días por variación de precios
                col.Item().PaddingTop(16).Background(Colors.Grey.Lighten3).Padding(10).Text(txt =>
                {
                    txt.Span("Vigencia: ").Bold();
                    txt.Span($"esta cotización (emitida el {c.Fecha:dd/MM/yyyy}) es válida por 3 días, " +
                             $"hasta el {c.FechaExpiracion:dd/MM/yyyy}. " +
                             "Los precios pueden variar después de ese plazo.");
                });

                col.Item().PaddingTop(6)
                    .Text("Este documento no es una factura fiscal. Los valores indicados incluyen ISV 15%.")
                    .FontSize(8).FontColor(Colors.Grey.Darken1);
            });
        }

        private void PiePagina(IContainer container)
        {
            container.PaddingTop(10)
                .DefaultTextStyle(t => t.FontSize(8).FontColor(Colors.Grey.Medium))
                .Row(row =>
                {
                    row.RelativeItem()
                        .Text($"{ConfigSar.NombreEmpresa} - RTN {ConfigSar.RTNEmpresa}");

                    row.RelativeItem().AlignRight().Text(txt =>
                    {
                        txt.Span("Página ");
                        txt.CurrentPageNumber();
                        txt.Span(" de ");
                        txt.TotalPages();
                    });
                });
        }

        private static string FormatoMoneda(decimal valor) =>
            $"L. {valor.ToString("N2", CultureInfo.InvariantCulture)}";
    }
}
