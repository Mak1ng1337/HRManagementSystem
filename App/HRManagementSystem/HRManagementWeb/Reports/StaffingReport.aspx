
<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="StaffingReport.aspx.cs" Inherits="HRManagementWeb.Reports.StaffingReport" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <title>Укомплектованность штатного расписания</title>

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

        .navigation {
            display: flex;
            gap: 12px;
            flex-wrap: wrap;
            margin-bottom: 20px;
        }

        .navigation a {
            display: inline-block;
            padding: 11px 20px;
            border-radius: 6px;
            background: #245b8f;
            color: white;
            text-decoration: none;
            font-weight: 600;
        }

        .navigation a:hover {
            background: #19446f;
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
            grid-template-columns: repeat(auto-fit, minmax(190px, 1fr));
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
    </style>
</head>

<body>
<form id="form1" runat="server">
    <div class="container">

        <div class="navigation">
            <a href="TurnoverReport.aspx">
                Динамика кадрового оборота →
            </a>
        </div>

        <h1>Укомплектованность штатного расписания и кадровый дефицит</h1>

        <div class="filters">
            <h2>Параметры отчёта</h2>

            <div class="filters-grid">

                <div class="field">
                    <label>Дата среза</label>
                    <asp:TextBox ID="txtReportDate" runat="server"
                        TextMode="Date" />
                </div>

                <div class="field">
                    <label>Подразделение</label>
                    <asp:DropDownList ID="ddlDepartment" runat="server" />
                </div>

                <div class="field">
                    <label>Должность</label>
                    <asp:DropDownList ID="ddlPosition" runat="server" />
                </div>

                <div class="field">
                    <label>График работы</label>
                    <asp:DropDownList ID="ddlSchedule" runat="server" />
                </div>

                <div class="field">
                    <label>Статус вакансии</label>
                    <asp:DropDownList ID="ddlVacancyStatus" runat="server">
                        <asp:ListItem Value="Все">Все</asp:ListItem>
                        <asp:ListItem Value="Полностью">Полностью укомплектованные</asp:ListItem>
                        <asp:ListItem Value="Частично">Частично укомплектованные</asp:ListItem>
                        <asp:ListItem Value="Вакантные">Вакантные</asp:ListItem>
                    </asp:DropDownList>
                </div>

                <div class="field">
                    <label>Порог укомплектованности, %</label>
                    <asp:TextBox ID="txtThreshold" runat="server"
                        Text="-1" />
                </div>

            </div>

            <asp:Button ID="btnApplyFilters" runat="server"
                Text="Сформировать отчёт"
                CssClass="filter-button"
                OnClick="btnApplyFilters_Click" />
        </div>

        <asp:Label ID="lblError" runat="server"
            CssClass="message" />

        <div class="kpi-grid">

            <div class="kpi-card">
                <span class="kpi-title">Штатные ставки</span>
                <asp:Label ID="lblStaffRates" runat="server"
                    CssClass="kpi-value" Text="0" />
            </div>

            <div class="kpi-card">
                <span class="kpi-title">Занято ставок</span>
                <asp:Label ID="lblOccupiedRates" runat="server"
                    CssClass="kpi-value" Text="0" />
            </div>

            <div class="kpi-card">
                <span class="kpi-title">Вакантные ставки</span>
                <asp:Label ID="lblVacantRates" runat="server"
                    CssClass="kpi-value" Text="0" />
            </div>

            <div class="kpi-card">
                <span class="kpi-title">Укомплектованность</span>
                <asp:Label ID="lblStaffingPercent" runat="server"
                    CssClass="kpi-value" Text="0,00 %" />
            </div>

        </div>

        <div class="report-section">
            <h2>Штатные позиции</h2>
            <div class="table-wrapper">
                <asp:GridView ID="gvStaffing" runat="server"
                    AutoGenerateColumns="False"
                    CssClass="report-table"
                    EmptyDataText="Нет данных по выбранным параметрам">

                    <Columns>
                        <asp:BoundField DataField="Подразделение" HeaderText="Подразделение" />
                        <asp:BoundField DataField="Должность" HeaderText="Должность" />
                        <asp:BoundField DataField="График работы" HeaderText="График работы" />
                        <asp:BoundField DataField="Штатные ставки" HeaderText="Штатные ставки" DataFormatString="{0:N2}" />
                        <asp:BoundField DataField="Занято ставок" HeaderText="Занято ставок" DataFormatString="{0:N2}" />
                        <asp:BoundField DataField="Вакантные ставки" HeaderText="Вакантные ставки" DataFormatString="{0:N2}" />
                        <asp:BoundField DataField="Количество сотрудников" HeaderText="Сотрудники" />
                        <asp:BoundField DataField="Укомплектованность процентов" HeaderText="Укомплектованность, %" DataFormatString="{0:N2}" />
                    </Columns>

                </asp:GridView>
            </div>
        </div>

        <div class="report-section">
            <h2>Ближайшее окончание срочных трудовых договоров</h2>
            <div class="table-wrapper">
                <asp:GridView ID="gvExpiringContracts" runat="server"
                    AutoGenerateColumns="False"
                    CssClass="report-table"
                    EmptyDataText="Нет срочных договоров, срок которых скоро заканчивается">

                    <Columns>
                        <asp:BoundField DataField="Табельный номер" HeaderText="Табельный номер" />
                        <asp:BoundField DataField="Фамилия" HeaderText="Фамилия" />
                        <asp:BoundField DataField="Имя" HeaderText="Имя" />
                        <asp:BoundField DataField="Отчество" HeaderText="Отчество" />
                        <asp:BoundField DataField="Номер договора" HeaderText="Номер договора" />
                        <asp:BoundField DataField="Дата окончания договора" HeaderText="Дата окончания" DataFormatString="{0:dd.MM.yyyy}" />
                        <asp:BoundField DataField="Осталось дней" HeaderText="Осталось дней" />
                    </Columns>

                </asp:GridView>
            </div>
        </div>

    </div>
</form>
</body>
</html>
