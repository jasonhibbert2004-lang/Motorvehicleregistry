<%@ Page Title="Dashboard" Language="C#" MasterPageFile="~/Site.Master"
    AutoEventWireup="true" CodeBehind="Dashboard.aspx.cs"
    Inherits="MotorVehicleRegistration.Dashboard" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">

    <div class="container mt-5">
        <h2>My Dashboard</h2>
        <p class="text-muted">Overview of your vehicle registrations.</p>

        <div class="row mt-4">

            <div class="col-md-4 mb-3">
                <div class="card shadow-sm p-3">
                    <h5>My Vehicles</h5>
                    <h2><asp:Label ID="lblVehicleCount" runat="server" Text="0" /></h2>
                </div>
            </div>

            <div class="col-md-4 mb-3">
                <div class="card shadow-sm p-3">
                    <h5>Active Registrations</h5>
                    <h2><asp:Label ID="lblActiveCount" runat="server" Text="0" /></h2>
                </div>
            </div>

            <div class="col-md-4 mb-3">
                <div class="card shadow-sm p-3">
                    <h5>Expiring Within 30 Days</h5>
                    <h2><asp:Label ID="lblExpiringCount" runat="server" Text="0" /></h2>
                </div>
            </div>

        </div>

        <div class="mt-4">
            <a href="MyVehicles.aspx" class="btn btn-primary">View My Vehicles</a>
            <a href="LinkVehicle.aspx" class="btn btn-outline-primary">Link a Vehicle</a>
        </div>
    </div>

</asp:Content>
