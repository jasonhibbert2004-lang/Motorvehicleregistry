<%@ Page Title="My Vehicles" Language="C#" MasterPageFile="~/Site.Master"
    AutoEventWireup="true" CodeBehind="MyVehicles.aspx.cs"
    Inherits="MotorVehicleRegistration.MyVehicles" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">

    <div class="container mt-5">
        <h2>My Vehicle Registrations</h2>
        <p class="text-muted">Vehicles linked to your account.</p>

        <asp:GridView ID="gvVehicles" runat="server"
            CssClass="table table-bordered table-striped mt-4"
            AutoGenerateColumns="False"
            EmptyDataText="No vehicles are currently linked to your account.">

            <Columns>
                <asp:BoundField DataField="RegistrationNumber" HeaderText="Registration Number" />
                <asp:BoundField DataField="Make" HeaderText="Make" />
                <asp:BoundField DataField="Model" HeaderText="Model" />
                <asp:BoundField DataField="ModelYear" HeaderText="Year" />
                <asp:BoundField DataField="RegistrationExpiryDate" HeaderText="Expiry Date" DataFormatString="{0:dd MMM yyyy}" />
            </Columns>

        </asp:GridView>

        <a href="LinkVehicle.aspx" class="btn btn-primary">Link Another Vehicle</a>
    </div>

</asp:Content>
