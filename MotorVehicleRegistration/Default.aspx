
<%@ Page Title="Home" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="MotorVehicleRegistration._Default" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">

    <!-- Main welcome section -->
    <div class="container py-5">

        <div class="row align-items-center">

            <div class="col-lg-8">

                <h1 class="display-5 fw-bold mb-3">
                    Motor Vehicle Registration Portal
                </h1>

                <p class="lead text-muted mb-4">
                    Manage your motor vehicle registration online.
                    View your vehicles, link registrations to your profile
                    and keep track of your registration details.
                </p>

                <!-- Buttons for users who have not logged in -->
                <a runat="server" href="~/Account/Login"
                    class="btn btn-primary btn-lg me-2">
                    Log In
                </a>

                <a runat="server" href="~/Account/Register"
                    class="btn btn-outline-primary btn-lg">
                    Create Account
                </a>

            </div>

            <div class="col-lg-4 text-center mt-4 mt-lg-0">

                <!-- Simple visual representation of the portal -->
                <div class="bg-light rounded-3 p-5">
                    <h1 class="display-1 text-primary">
                        🚗
                    </h1>
                    <h5 class="fw-bold">Your Vehicle, Your Records</h5>
                    <p class="text-muted mb-0">
                        Access your registration information in one place.
                    </p>
                </div>

            </div>

        </div>

        <hr class="my-5" />

        <!-- Main services offered by the website -->
        <h2 class="text-center fw-bold mb-4">Our Services</h2>

        <div class="row g-4">

            <!-- Service 1 -->
            <div class="col-md-4">
                <div class="card h-100 shadow-sm">
                    <div class="card-body text-center p-4">

                        <h5 class="card-title fw-bold">
                            View Vehicle Registrations
                        </h5>

                        <p class="card-text text-muted">
                            View the motor vehicles currently linked
                            to your online profile.
                        </p>

                    </div>
                </div>
            </div>

            <!-- Service 2 -->
            <div class="col-md-4">
                <div class="card h-100 shadow-sm">
                    <div class="card-body text-center p-4">

                        <h5 class="card-title fw-bold">
                            Link a Vehicle
                        </h5>

                        <p class="card-text text-muted">
                            Add an existing motor vehicle registration
                            to your personal profile.
                        </p>

                    </div>
                </div>
            </div>

            <!-- Service 3 -->
            <div class="col-md-4">
                <div class="card h-100 shadow-sm">
                    <div class="card-body text-center p-4">

                        <h5 class="card-title fw-bold">
                            Registration Information
                        </h5>

                        <p class="card-text text-muted">
                            Access important information about your
                            vehicle registration and expiry date.
                        </p>

                    </div>
                </div>
            </div>

        </div>

    </div>

</asp:Content>
