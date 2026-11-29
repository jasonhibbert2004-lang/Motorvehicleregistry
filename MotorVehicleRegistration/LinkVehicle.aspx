
<%@ Page Title="Link a Vehicle" Language="C#" MasterPageFile="~/Site.Master"
    AutoEventWireup="true" CodeBehind="LinkVehicle.aspx.cs"
    Inherits="MotorVehicleRegistration.LinkVehicle" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">

    <div class="container mt-5" style="max-width: 650px;">
        <h2>Link a Vehicle</h2>
        <p class="text-muted">Enter your vehicle's registration and chassis number.</p>

        <div class="mb-3">
            <label class="form-label">Registration Number</label>
            <asp:TextBox ID="txtRegistrationNumber" runat="server"
                CssClass="form-control" placeholder="e.g. 1234 AB" />
        </div>

        <div class="mb-3">
            <label class="form-label">Chassis Number</label>
            <asp:TextBox ID="txtChassisNumber" runat="server"
                CssClass="form-control" placeholder="Enter chassis number" />
        </div>

        <asp:Button ID="btnLinkVehicle" runat="server"
            Text="Link Vehicle" CssClass="btn btn-primary"
            OnClick="btnLinkVehicle_Click" />

        <div class="mt-3">
            <asp:Label ID="lblMessage" runat="server" />
        </div>
    </div>

</asp:Content>
