<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="AdminDashboardUC.ascx.cs" Inherits="HelpDesk_v1.UserControl.AdminDashboardUC" %>
<%@ Register Assembly="DevExpress.XtraCharts.v21.1.Web, Version=21.1.3.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.XtraCharts.Web" TagPrefix="dx" %>

<%@ Register Assembly="DevExpress.Web.v21.1, Version=21.1.3.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.XtraCharts.Web" TagPrefix="dx" %>
<br />

<link href="../Content/css/Dashboard/sb-admin-2.min.css" rel="stylesheet" />

<div id="wrapper">
    <div id="content-wrapper" class="d-flex flex-column">

        <div id="content">
            <div class="container-fluid">
                <div class="d-sm-flex align-items-center justify-content-between mb-4">
                    <h1 class="h3 mb-0 text-gray-800">Dashboard</h1>
                </div>
                <h4>Tickets</h4>
              <p class="text-muted">The statistics shown below are for the year <%= DateTime.Now.Year %>.</p>
                   <div class="row">
                    <div class="col-xl-2 col-md-6 mb-4">
                        <div class="card border-left-primary shadow h-100 py-2">
                            <div class="card-body">
                                <div class="row no-gutters align-items-center">
                                    <div class="col mr-2">
                                        <div class="text-xs font-weight-bold text-primary text-uppercase mb-1">
                                            ALL Tickets
                                        </div>
                                        <div class="h5 mb-0 font-weight-bold text-gray-800">
                                            <asp:Label ID="lblTotalTickets" runat="server" />
                                        </div>
                                    </div>
                                    <div class="col-auto">
                                        <i class="fas fa-calendar fa-2x text-gray-300"></i>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>

                    <div class="col-xl-2 col-md-6 mb-4">
                        <div class="card border-left-success shadow h-100 py-2">
                            <div class="card-body">
                                <div class="row no-gutters align-items-center">
                                    <div class="col mr-2">
                                        <div class="text-xs font-weight-bold text-success text-uppercase mb-1">
                                            Completed
                                        </div>
                                        <div class="h5 mb-0 font-weight-bold text-gray-800">
                                            <asp:Label ID="lblcompletedTickets" runat="server" />
                                        </div>
                                    </div>
                                    <div class="col-auto">
                                        <i class="fas fa-dollar-sign fa-2x text-gray-300"></i>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>

                    <div class="col-xl-2 col-md-6 mb-4">
                        <div class="card border-left-info shadow h-100 py-2">
                            <div class="card-body">
                                <div class="row no-gutters align-items-center">
                                    <div class="col mr-2">
                                        <div class="text-xs font-weight-bold text-info text-uppercase mb-1">
                                            Resolved
                                        </div>
                                        <div class="row no-gutters align-items-center">
                                            <div class="col-auto">
                                                <div class="h5 mb-0 mr-3 font-weight-bold text-gray-800">
                                                    <asp:Label ID="lblResolvedTickets" runat="server" />
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                    <div class="col-auto">
                                        <i class="fas fa-clipboard-list fa-2x text-gray-300"></i>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                                                            <div class="col-xl-2 col-md-6 mb-4">
                        <div class="card border-left-warning shadow h-100 py-2">
                            <div class="card-body">
                                <div class="row no-gutters align-items-center">
                                    <div class="col mr-2">
                                        <div class="text-xs font-weight-bold text-warning text-uppercase mb-1">
                                            Onhold
                                        </div>
                                        <div class="h5 mb-0 font-weight-bold text-gray-800">
                                            <asp:Label ID="lblOnholdTickets" runat="server" />
                                        </div>
                                    </div>
                                    <div class="col-auto">
                                        <i class="fas fa-dollar-sign fa-2x text-gray-300"></i>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>

                    <div class="col-xl-2 col-md-6 mb-4">
                        <div class="card border-left-warning shadow h-100 py-2">
                            <div class="card-body">
                                <div class="row no-gutters align-items-center">
                                    <div class="col mr-2">
                                        <div class="text-xs font-weight-bold text-warning text-uppercase mb-1">
                                            In Progress
                                        </div>
                                        <div class="h5 mb-0 font-weight-bold text-gray-800">
                                            <asp:Label ID="lblInProgressTickets" runat="server" />
                                        </div>
                                    </div>
                                    <div class="col-auto">
                                        <i class="fas fa-comments fa-2x text-gray-300"></i>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>

                    <div class="col-xl-2 col-md-6 mb-4">
                        <div class="card border-left-danger shadow h-100 py-2">
                            <div class="card-body">
                                <div class="row no-gutters align-items-center">
                                    <div class="col mr-2">
                                        <div class="text-xs font-weight-bold text-danger text-uppercase mb-1">
                                            Open
                                        </div>
                                        <div class="h5 mb-0 font-weight-bold text-gray-800">
                                            <asp:Label ID="lblOpenTickets" runat="server" />
                                        </div>
                                    </div>
                                    <div class="col-auto">
                                        <i class="fas fa-calendar fa-2x text-gray-300"></i>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>



                </div>
                <div class="row">
            <div class="col-xl-2 col-md-6 mb-4">
                        <div class="card border-left-danger shadow h-100 py-2">
                            <div class="card-body">
                                <div class="row no-gutters align-items-center">
                                    <div class="col mr-2">
                                        <div class="text-xs font-weight-bold text-danger text-uppercase mb-1">
                                         Reopen Tickets
                                        </div>
                                        <div class="h5 mb-0 font-weight-bold text-gray-800">
                                            <asp:Label ID="lblReopenTickets" runat="server" />
                                        </div>
                                    </div>
                                    <div class="col-auto">
                                        <i class="fas fa-calendar fa-2x text-gray-300"></i>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>

                          <div class="col-xl-2 col-md-6 mb-4">
                        <div class="card border-left-danger shadow h-100 py-2">
                            <div class="card-body">
                                <div class="row no-gutters align-items-center">
                                    <div class="col mr-2">
                                        <div class="text-xs font-weight-bold text-danger text-uppercase mb-1">
                                         Created 
                                        </div>
                                        <div class="h5 mb-0 font-weight-bold text-gray-800">
                                            <asp:Label ID="lblCreatedTickets" runat="server" />
                                        </div>
                                    </div>
                                    <div class="col-auto">
                                        <i class="fas fa-calendar fa-2x text-gray-300"></i>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>


                    <div class="col-xl-2 col-md-6 mb-4">
                        <div class="card border-left-danger shadow h-100 py-2">
                            <div class="card-body">
                                <div class="row no-gutters align-items-center">
                                    <div class="col mr-2">
                                        <div class="text-xs font-weight-bold text-info text-danger mb-1">
                                            Deferred
                                        </div>
                                        <div class="row no-gutters align-items-center">
                                            <div class="col-auto">
                                                <div class="h5 mb-0 mr-3 font-weight-bold text-gray-800">
                                                    <asp:Label ID="lblDeferredTickets" runat="server" />
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                    <div class="col-auto">
                                        <i class="fas fa-clipboard-list fa-2x text-gray-300"></i>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>

                    <div class="col-xl-2 col-md-6 mb-4">
                        <div class="card border-left-dark shadow h-100 py-2">
                            <div class="card-body">
                                <div class="row no-gutters align-items-center">
                                    <div class="col mr-2">
                                        <div class="text-xs font-weight-bold text-dark text-uppercase mb-1" style="font: bold">
                                            Canceled
                                        </div>
                                        <div class="h5 mb-0 font-weight-bold text-gray-800">
                                            <asp:Label ID="lblCanceledTickets" runat="server" />
                                        </div>
                                    </div>
                                    <div class="col-auto">
                                        <i class="fas fa-comments fa-2x text-gray-300"></i>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                         <div class="col-xl-2 col-md-6 mb-4">
                        <div class="card border-left-dark shadow h-100 py-2">
                            <div class="card-body">
                                <div class="row no-gutters align-items-center">
                                    <div class="col mr-2">
                                        <div class="text-xs font-weight-bold text-dark text-uppercase mb-1" style="font: bold">
                                            Rejected
                                        </div>
                                        <div class="h5 mb-0 font-weight-bold text-gray-800">
                                            <asp:Label ID="lblRejectedTickets" runat="server" />
                                        </div>
                                    </div>
                                    <div class="col-auto">
                                        <i class="fas fa-comments fa-2x text-gray-300"></i>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>
</div>

<div id="wrapper">
    <div id="content-wrapper" class="d-flex flex-column">
        <div id="content">
            <div class="container-fluid">
                <h4>Requests</h4>
         <p class="text-muted">The statistics shown below are for the year <%= DateTime.Now.Year %>.</p>
                <div class="row">
                    <div class="col-xl-2 col-md-6 mb-4">
                        <div class="card border-left-primary shadow h-100 py-2">
                            <div class="card-body">
                                <div class="row no-gutters align-items-center">
                                    <div class="col mr-2">
                                        <div class="text-xs font-weight-bold text-primary text-uppercase mb-1">
                                            ALL Requests
                                        </div>
                                        <div class="h5 mb-0 font-weight-bold text-gray-800">
                                            <asp:Label ID="lblTotalRequests" runat="server" />
                                        </div>
                                    </div>
                                    <div class="col-auto">
                                        <i class="fas fa-calendar fa-2x text-gray-300"></i>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                    <div class="col-xl-2 col-md-6 mb-4">
                        <div class="card border-left-success shadow h-100 py-2">
                            <div class="card-body">
                                <div class="row no-gutters align-items-center">
                                    <div class="col mr-2">
                                        <div class="text-xs font-weight-bold text-success text-uppercase mb-1">
                                            Completed
                                        </div>
                                        <div class="h5 mb-0 font-weight-bold text-gray-800">
                                            <asp:Label ID="lblcompletedRequests" runat="server" />
                                        </div>
                                    </div>
                                    <div class="col-auto">
                                        <i class="fas fa-dollar-sign fa-2x text-gray-300"></i>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                    <div class="col-xl-2 col-md-6 mb-4">
                        <div class="card border-left-info shadow h-100 py-2">
                            <div class="card-body">
                                <div class="row no-gutters align-items-center">
                                    <div class="col mr-2">
                                        <div class="text-xs font-weight-bold text-info text-uppercase mb-1">
                                            Resolved
                                        </div>
                                        <div class="row no-gutters align-items-center">
                                            <div class="col-auto">
                                                <div class="h5 mb-0 mr-3 font-weight-bold text-gray-800">
                                                    <asp:Label ID="lblResolvedRequests" runat="server" />
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                    <div class="col-auto">
                                        <i class="fas fa-clipboard-list fa-2x text-gray-300"></i>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                    <div class="col-xl-2 col-md-6 mb-4">
                        <div class="card border-left-warning shadow h-100 py-2">
                            <div class="card-body">
                                <div class="row no-gutters align-items-center">
                                    <div class="col mr-2">
                                        <div class="text-xs font-weight-bold text-warning text-uppercase mb-1">
                                            In Progress
                                        </div>
                                        <div class="h5 mb-0 font-weight-bold text-gray-800">
                                            <asp:Label ID="lblInProgressRequests" runat="server" />
                                        </div>
                                    </div>
                                    <div class="col-auto">
                                        <i class="fas fa-comments fa-2x text-gray-300"></i>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                                        <div class="col-xl-2 col-md-6 mb-4">
                        <div class="card border-left-warning shadow h-100 py-2">
                            <div class="card-body">
                                <div class="row no-gutters align-items-center">
                                    <div class="col mr-2">
                                        <div class="text-xs font-weight-bold text-warning text-uppercase mb-1">
                                            Onhold
                                        </div>
                                        <div class="h5 mb-0 font-weight-bold text-gray-800">
                                            <asp:Label ID="lblOnholdRequests" runat="server" />
                                        </div>
                                    </div>
                                    <div class="col-auto">
                                        <i class="fas fa-dollar-sign fa-2x text-gray-300"></i>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>

                    
                    <div class="col-xl-2 col-md-6 mb-4">
                        <div class="card border-left-danger shadow h-100 py-2">
                            <div class="card-body">
                                <div class="row no-gutters align-items-center">
                                    <div class="col mr-2">
                                        <div class="text-xs font-weight-bold text-danger text-uppercase mb-1">
                                            Open
                                        </div>
                                        <div class="h5 mb-0 font-weight-bold text-gray-800">
                                            <asp:Label ID="lblOpenRequests" runat="server" />
                                        </div>
                                    </div>
                                    <div class="col-auto">
                                        <i class="fas fa-calendar fa-2x text-gray-300"></i>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>

                </div>
                <div class="row">
                    <div class="col-xl-2 col-md-6 mb-4">
                        <div class="card border-left-danger shadow h-100 py-2">
                            <div class="card-body">
                                <div class="row no-gutters align-items-center">
                                    <div class="col mr-2">
                                        <div class="text-xs font-weight-bold text-info text-danger mb-1">
                                            Deferred
                                        </div>
                                        <div class="row no-gutters align-items-center">
                                            <div class="col-auto">
                                                <div class="h5 mb-0 mr-3 font-weight-bold text-gray-800">
                                                    <asp:Label ID="lblDeferredRequests" runat="server" />
                                                </div>
                                            </div>
                                         
                                        </div>
                                    </div>
                                    <div class="col-auto">
                                        <i class="fas fa-clipboard-list fa-2x text-gray-300"></i>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                    <div class="col-xl-2 col-md-6 mb-4">
                        <div class="card border-left-dark shadow h-100 py-2">
                            <div class="card-body">
                                <div class="row no-gutters align-items-center">
                                    <div class="col mr-2">
                                        <div class="text-xs font-weight-bold text-dark text-uppercase mb-1" style="font: bold">
                                            Canceled
                                        </div>
                                        <div class="h5 mb-0 font-weight-bold text-gray-800">
                                            <asp:Label ID="lblCanceledRequests" runat="server" />
                                        </div>
                                    </div>
                                    <div class="col-auto">
                                        <i class="fas fa-comments fa-2x text-gray-300"></i>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>

                     <div class="col-xl-2 col-md-6 mb-4">
                        <div class="card border-left-dark shadow h-100 py-2">
                            <div class="card-body">
                                <div class="row no-gutters align-items-center">
                                    <div class="col mr-2">
                                        <div class="text-xs font-weight-bold text-dark text-uppercase mb-1" style="font: bold">
                                            Rejected
                                        </div>
                                        <div class="h5 mb-0 font-weight-bold text-gray-800">
                                            <asp:Label ID="lblRejectedRequests" runat="server" />
                                        </div>
                                    </div>
                                    <div class="col-auto">
                                        <i class="fas fa-comments fa-2x text-gray-300"></i>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>

                        
                </div>
            </div>
        </div>
    </div>
</div>

<dx:ASPxFormLayout runat="server" ID="ASPxFormLayout2" CssClass="formLayout2" Font-Size="small" Font-Bold="true" Width="100%">

    <SettingsAdaptivity AdaptivityMode="SingleColumnWindowLimit" SwitchToSingleColumnAtWindowInnerWidth="500" />
    <Items>
        <dx:LayoutGroup Caption="Tickets Details Graph " ColCount="1" GroupBoxDecoration="HeadingLine" UseDefaultPaddings="false" Paddings-PaddingTop="0">
            <Paddings PaddingTop="0px"></Paddings>
            <GroupBoxStyle>
                <Caption Font-Bold="true" />
            </GroupBoxStyle>
            <Items>
       

                         <dx:LayoutItem Caption="">
                    <LayoutItemNestedControlCollection>
                        <dx:LayoutItemNestedControlContainer>


                              <span style="margin-left: 5px;">Year</span>
<asp:DropDownList ID="YearDropDownList3" runat="server" AutoPostBack="true" OnSelectedIndexChanged="YearDropDownList3_SelectedIndexChanged" Width="20%">
</asp:DropDownList>

                            <span style="margin-left: 5px;">Quarter</span>
<asp:DropDownList ID="QuarterDropDownList" runat="server" AutoPostBack="true" OnSelectedIndexChanged="QuarterDropDownList_SelectedIndexChanged" Width="20%">
    <asp:ListItem Text="Please select  quarter" Value="0" />
    <asp:ListItem Text="Q1 (Jan-Mar)" Value="Q1" />
    <asp:ListItem Text="Q2 (Apr-Jun)" Value="Q2" />
    <asp:ListItem Text="Q3 (Jul-Sep)" Value="Q3" />
    <asp:ListItem Text="Q4 (Oct-Dec)" Value="Q4" />
</asp:DropDownList>

                            
                        </dx:LayoutItemNestedControlContainer>
                    </LayoutItemNestedControlCollection>
                </dx:LayoutItem>
            </Items>
        </dx:LayoutGroup>
    </Items>
</dx:ASPxFormLayout>
<dx:ASPxFormLayout runat="server" ID="ASPxFormLayout3" CssClass="formLayout2" Font-Size="small" Font-Bold="true" Width="100%">

    <SettingsAdaptivity AdaptivityMode="SingleColumnWindowLimit" SwitchToSingleColumnAtWindowInnerWidth="500" />
    <Items>
        <dx:LayoutGroup Caption=" " ColCount="1" GroupBoxDecoration="None" UseDefaultPaddings="false" Paddings-PaddingTop="0">
            <Paddings PaddingTop="0px"></Paddings>
            <GroupBoxStyle>
                <Caption Font-Bold="true" />
            </GroupBoxStyle>
            <Items>
 

<dx:LayoutItem Caption="">
    <LayoutItemNestedControlCollection>
        <dx:LayoutItemNestedControlContainer>
<dx:WebChartControl ID="WebChartControl3" runat="server" Height="500px"  ClientInstanceName="chart"
                    CrosshairEnabled="True" SideBySideEqualBarWidth="True" RenderFormat="Svg">
    <SeriesSerializable>
    </SeriesSerializable>
    <BorderOptions Visibility="False" />
    <Titles>
    </Titles>
    <BorderOptions Visibility="False" ></BorderOptions>
    <Legend AlignmentHorizontal="Left" AlignmentVertical="Top"></Legend>
    <DiagramSerializable>
        <XYDiagram>
            <Scrolling Enabled="True" />
        </XYDiagram>
    </DiagramSerializable>
    <CrosshairOptions GroupHeaderPattern="{A:yyyy}" LinesMode="Free"/>
</dx:WebChartControl>
        </dx:LayoutItemNestedControlContainer>
    </LayoutItemNestedControlCollection>
</dx:LayoutItem>
            </Items>
        </dx:LayoutGroup>
    </Items>
</dx:ASPxFormLayout>
<dx:ASPxFormLayout runat="server" ID="ASPxFormLayout4" CssClass="formLayout2" Font-Size="small" Font-Bold="true" Width="100%">

    <SettingsAdaptivity AdaptivityMode="SingleColumnWindowLimit" SwitchToSingleColumnAtWindowInnerWidth="500" />
    <Items>
        <dx:LayoutGroup Caption="Reopen Ticket Graph " ColCount="1" GroupBoxDecoration="HeadingLine" UseDefaultPaddings="false" Paddings-PaddingTop="0">
            <Paddings PaddingTop="0px"></Paddings>
            <GroupBoxStyle>
                <Caption Font-Bold="true" />
            </GroupBoxStyle>
            <Items>
                <dx:LayoutItem Caption="">
                    <LayoutItemNestedControlCollection>
                        <dx:LayoutItemNestedControlContainer>

                            <span style="margin-left: 5px;">Year</span>
                            <asp:DropDownList ID="YearDropDownList9" runat="server" AutoPostBack="true" OnSelectedIndexChanged="YearDropDownListReopenTicket_SelectedIndexChanged" Width="20%">
                            </asp:DropDownList>
                            
                            <dx:WebChartControl ID="WebChartControl4" runat="server" Height="500px" Width="1200px" ClientInstanceName="chart"
                                CrosshairEnabled="True" SideBySideEqualBarWidth="True" RenderFormat="Svg">
                                <SeriesSerializable>
                                    
                                </SeriesSerializable>
                                <BorderOptions Visibility="False" />
                                <Titles>
                                </Titles>
                                <BorderOptions Visibility="False" ></BorderOptions>
                                <Legend AlignmentHorizontal="Left" AlignmentVertical="Top"  ></Legend>
                                <DiagramSerializable>
                                </DiagramSerializable>
                                <CrosshairOptions GroupHeaderPattern="{A:yyyy}" LinesMode="Free"/>
                            </dx:WebChartControl>
                        </dx:LayoutItemNestedControlContainer>
                    </LayoutItemNestedControlCollection>
                </dx:LayoutItem>
            </Items>
        </dx:LayoutGroup>
    </Items>
</dx:ASPxFormLayout>

<dx:ASPxFormLayout runat="server" ID="formLayout2" CssClass="formLayout2" Font-Size="small" Font-Bold="true" Width="100%">

    <SettingsAdaptivity AdaptivityMode="SingleColumnWindowLimit" SwitchToSingleColumnAtWindowInnerWidth="500" />
    <Items>
        <dx:LayoutGroup Caption="Tickets Graph " ColCount="1" GroupBoxDecoration="HeadingLine" UseDefaultPaddings="false" Paddings-PaddingTop="0">
            <Paddings PaddingTop="0px"></Paddings>
            <GroupBoxStyle>
                <Caption Font-Bold="true" />
            </GroupBoxStyle>
            <Items>
                <dx:LayoutItem Caption="">
                    <LayoutItemNestedControlCollection>
                        <dx:LayoutItemNestedControlContainer>

                            <span style="margin-left: 5px;">Year</span>
                            <asp:DropDownList ID="YearDropDownList" runat="server" AutoPostBack="true" OnSelectedIndexChanged="YearDropDownList_SelectedIndexChanged" Width="20%">
                            </asp:DropDownList>
                            
                            <dx:WebChartControl ID="WebChartControl1" runat="server" Height="500px" Width="1200px" ClientInstanceName="chart"
                                CrosshairEnabled="True" SideBySideEqualBarWidth="True" RenderFormat="Svg">
                                <SeriesSerializable>
                                    
                                </SeriesSerializable>
                                <BorderOptions Visibility="False" />
                                <Titles>
                                </Titles>
                                <BorderOptions Visibility="False" ></BorderOptions>
                                <Legend AlignmentHorizontal="Left" AlignmentVertical="Top"  ></Legend>
                                <DiagramSerializable>
                                </DiagramSerializable>
                                <CrosshairOptions GroupHeaderPattern="{A:yyyy}" LinesMode="Free"/>
                            </dx:WebChartControl>
                        </dx:LayoutItemNestedControlContainer>
                    </LayoutItemNestedControlCollection>
                </dx:LayoutItem>
            </Items>
        </dx:LayoutGroup>
    </Items>
</dx:ASPxFormLayout>



<dx:ASPxFormLayout runat="server" ID="ASPxFormLayout1" CssClass="formLayout2" Font-Size="small" Font-Bold="true" Width="100%">

    <SettingsAdaptivity AdaptivityMode="SingleColumnWindowLimit" SwitchToSingleColumnAtWindowInnerWidth="500" />
    <Items>
        <dx:LayoutGroup Caption="Requests Graph " ColCount="1" GroupBoxDecoration="HeadingLine" UseDefaultPaddings="false" Paddings-PaddingTop="0">
            <Paddings PaddingTop="0px"></Paddings>
            <GroupBoxStyle>
                <Caption Font-Bold="true" />
            </GroupBoxStyle>
            <Items>
                <dx:LayoutItem Caption="">
                    <LayoutItemNestedControlCollection>
                        <dx:LayoutItemNestedControlContainer>
                                     <span style="margin-left: 5px;">Year</span>
                            <asp:DropDownList ID="YearDropDownList2" runat="server" AutoPostBack="true" OnSelectedIndexChanged="YearDropDownList2_SelectedIndexChanged" Width="20%">
                            </asp:DropDownList>

                            <dx:WebChartControl ID="WebChartControl2" runat="server" Height="500px" Width="1200px" ClientInstanceName="chart"
                                CrosshairEnabled="True" SideBySideEqualBarWidth="True" RenderFormat="Svg">
                                <SeriesSerializable>
                                </SeriesSerializable>
                                <BorderOptions Visibility="False" />
                                <Titles>
                                </Titles>
                                <BorderOptions Visibility="False"></BorderOptions>
                                 <Legend AlignmentHorizontal="Left" AlignmentVertical="Top"  ></Legend>
                                <DiagramSerializable>
                                </DiagramSerializable>
                                <CrosshairOptions GroupHeaderPattern="{A:yyyy}" />
                            </dx:WebChartControl>
                        </dx:LayoutItemNestedControlContainer>
                    </LayoutItemNestedControlCollection>
                </dx:LayoutItem>
            </Items>
        </dx:LayoutGroup>
    </Items>
</dx:ASPxFormLayout>