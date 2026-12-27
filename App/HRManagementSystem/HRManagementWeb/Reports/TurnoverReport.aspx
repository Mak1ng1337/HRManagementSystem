
<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="TurnoverReport.aspx.cs" Inherits="HRManagementWeb.Reports.TurnoverReport" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <title>Динамика кадрового оборота</title>

    <style>
        body {
            font-family: Segoe UI, Arial, sans-serif;
            margin: 0;
            padding: 25px;
            background: #f3f5f8;
            color: #263445;
        }

        .container {
            max-width: 1400px;
            margin: auto;
        }

        h1, h2 {
            color: #203b5a;
        }

        .filters, .report-section, .kpi-card {
            background: white;
            border-radius: 8px;
            padding: 20px;
            margin-bottom: 20px;
            box-shadow: 0 2px 8px rgba(0,0,0,.06);
        }

        .filters-grid {
            display: grid;
            grid-template-columns: repeat(auto-fit, minmax(190px, 1fr));
            gap: 15px;
        }

        .field label {
            display: block;
            margin-bottom: 6px;
            font-weight: 600;
        }

        input, select {
            width: 100%;
            box-sizing: border-box;
            padding: 9px;
            border: 1px solid #cbd3dd;
            border-radius: 5px;
        }

        .filter-button {
            margin-top: 18px;
            padding: 10px 24px;
            border: 0;
            border-radius: 5px;
            background: #245b8f;
            color: white;
            cursor: pointer;
        }

        .kpi-grid {
            display: grid;
            grid-template-columns: repeat(auto-fit, minmax(220px, 1fr));
            gap: 15px;
        }

        .kpi-title {
            color: #68788a;
            font-size: 14px;
        }

        .kpi-value {
            display: block;
            margin-top: 8px;
            font-size: 27px;
            font-weight: 700;
            color: #203b5a;
        }

        .table-wrapper {
            overflow-x: auto;
        }

        .report-table {
            width: 100%;
            border-collapse: collapse;
            background: white;
        }

        .report-table th {
            background: #e8eef5;
            color: #203b5a;
            text-align: left;
        }

        .report-table th, .report-table td {
            padding: 10px;
            border: 1px solid #dce2e9;
        }

        .report-table tr:nth-child(even) {
            background: #f8fafc;
        }

        .message {
            display: block;
            margin-bottom: 15px;
            color: #a12626;
            font-weight: 600;
        }

        .chart {
            width: 100%;
            height: 360px;
        }

        .chart-row {
            display: flex;
            align-items: flex-end;
            gap: 18px;
            min-width: 500px;
            height: 290px;
            padding: 20px 10px 0;
            border-bottom: 1px solid #b8c5d3;
        }

        .chart-group {
            flex: 1;
            display: flex;
            align-items: flex-end;
            justify-content: center;
            gap: 5px;
            height: 100%;
        }

        .bar {
            width: 24px;
            min-height: 2px;
            border-radius: 4px 4px 0 0;
        }

        .bar-hired {
            background: #3279b7;
        }

        .bar-fired {
            background: #dc8052;
        }

        .chart-label {
            text-align: center;
            font-size: 12px;
            margin-top: 8px;
            color: #526477;
        }

        .legend {
            display: flex;
            gap: 25px;
            margin-bottom: 12px;
        }

        .legend-item {
            display: flex;
            align-items: center;
            gap: 7px;
        }

        .legend-color {
            width: 13px;
            height: 13px;
            display: inline-block;
            border-radius: 3px;
        }
    </style>
</head>

<body>
<form id="form1" runat="server">
    <div class="container">

        <div style="margin-bottom:20px;">
            <a href="StaffingReport.aspx"
                style="display:inline-block; padding:11px 20px;
                border-radius:6px; background:#245b8f;
                color:white; text-decoration:none;
                font-weight:600;">
                    ← Укомплектованность штатного расписания
            </a>
        </div>

<h1>Динамика кадрового оборота</h1>

        <div class="filters">
            <h2>Параметры отчёта</h2>

            <div class="filters-grid">

                <div class="field">
                    <label>Дата начала</label>
                    <asp:TextBox ID="txtStartDate" runat="server"
                        TextMode="Date" />
                </div>

                <div class="field">
                    <label>Дата окончания</label>
                    <asp:TextBox ID="txtEndDate" runat="server"
                        TextMode="Date" />
                </div>

                <div class="field">
                    <label>Группировка</label>
                    <asp:DropDownList ID="ddlGrouping" runat="server">
                        <asp:ListItem Value="Month">По месяцам</asp:ListItem>
                        <asp:ListItem Value="Quarter">По кварталам</asp:ListItem>
                    </asp:DropDownList>
                </div>

                <div class="field">
                    <label>Разрез</label>
                    <asp:DropDownList ID="ddlView" runat="server">
                        <asp:ListItem Value="Organization">Вся организация</asp:ListItem>
                        <asp:ListItem Value="Department">По подразделениям</asp:ListItem>
                    </asp:DropDownList>
                </div>

                <div class="field">
                    <label>Подразделение</label>
                    <asp:DropDownList ID="ddlDepartment" runat="server" />
                </div>

            </div>

            <asp:Button ID="btnBuildReport" runat="server"
                Text="Сформировать отчёт"
                CssClass="filter-button"
                OnClick="btnBuildReport_Click" />
        </div>

        <asp:Label ID="lblError" runat="server"
            CssClass="message" />

        <div class="kpi-grid">

            <div class="kpi-card">
                <span class="kpi-title">Принято сотрудников</span>
                <asp:Label ID="lblHired" runat="server"
                    CssClass="kpi-value" Text="0" />
            </div>

            <div class="kpi-card">
                <span class="kpi-title">Уволено сотрудников</span>
                <asp:Label ID="lblFired" runat="server"
                    CssClass="kpi-value" Text="0" />
            </div>

            <div class="kpi-card">
                <span class="kpi-title">Средняя численность</span>
                <asp:Label ID="lblAverage" runat="server"
                    CssClass="kpi-value" Text="0" />
            </div>

            <div class="kpi-card">
                <span class="kpi-title">Коэффициент оборота</span>
                <asp:Label ID="lblTurnoverRate" runat="server"
                    CssClass="kpi-value" Text="0,00 %" />
            </div>

        </div>

        <div class="report-section">
            <h2>Приём и увольнение сотрудников</h2>

            <div class="legend">
                <span class="legend-item">
                    <span class="legend-color" style="background:#3279b7"></span>
                    Принято
                </span>

                <span class="legend-item">
                    <span class="legend-color" style="background:#dc8052"></span>
                    Уволено
                </span>
            </div>

            <div class="table-wrapper">
                <asp:Repeater ID="rptChart" runat="server">
                    <HeaderTemplate>
                        <div class="chart-row">
                    </HeaderTemplate>

                    <ItemTemplate>
                        <div class="chart-group">
                            <div class="bar bar-hired"
                                title='<%# "Принято: " + Eval("Принято") %>'
                                style='<%# "height:" + Eval("ВысотаПринято") + "px" %>'>
                            </div>

                            <div class="bar bar-fired"
                                title='<%# "Уволено: " + Eval("Уволено") %>'
                                style='<%# "height:" + Eval("ВысотаУволено") + "px" %>'>
                            </div>
                        </div>
                    </ItemTemplate>

                    <FooterTemplate>
                        </div>
                    </FooterTemplate>
                </asp:Repeater>
            </div>
        </div>

        <div class="report-section">
            <h2>Показатели по периодам</h2>

            <div class="table-wrapper">
                <asp:GridView ID="gvTurnover" runat="server"
                    AutoGenerateColumns="False"
                    CssClass="report-table"
                    EmptyDataText="Нет кадровых событий за выбранный период">

                    <Columns>
                        <asp:BoundField DataField="Период" HeaderText="Период" />
                        <asp:BoundField DataField="Подразделение" HeaderText="Подразделение" />
                        <asp:BoundField DataField="Принято" HeaderText="Принято" />
                        <asp:BoundField DataField="Уволено" HeaderText="Уволено" />
                        <asp:BoundField DataField="Численность на начало" HeaderText="Численность на начало" />
                        <asp:BoundField DataField="Численность на конец" HeaderText="Численность на конец" />
                        <asp:BoundField DataField="Средняя численность" HeaderText="Средняя численность" DataFormatString="{0:N2}" />
                        <asp:BoundField DataField="Коэффициент оборота процентов" HeaderText="Коэффициент оборота, %" DataFormatString="{0:N2}" />
                    </Columns>

                </asp:GridView>
            </div>
        </div>

    </div>
</form>
</body>
</html>
