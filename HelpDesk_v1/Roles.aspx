<%@ Page Title="" Language="C#" MasterPageFile="~/Admin.Master" AutoEventWireup="true" CodeBehind="Roles.aspx.cs" Inherits="HelpDesk_v1.Rloes" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

      <style>
        .right-align {
            text-align: right;
        }
    </style>
    <br />
    <div class="right-align">
        <dx:ASPxButton ID="CreateNewRole" runat="server" Text="Create New Role" OnClick="CreateNewRole_Click" Theme="Metropolis">
            <Image IconID="dashboards_xaxissettings_svg_16x16">
            </Image>
        </dx:ASPxButton>
    </div>

    <dx:ASPxPopupControl ID="PopupControl" runat="server" ShowOnPageLoad="false" ClientInstanceName="modal1" HeaderText="Create Role" CloseOnEscape="false" CloseAction="CloseButton" ShowFooter="true" Font-Size="Small">
        <ContentStyle Paddings-Padding="0" Paddings-PaddingTop="12">
            <Paddings Padding="0px" PaddingTop="12px"></Paddings>
        </ContentStyle>
        <SettingsAdaptivity Mode="Always" VerticalAlign="WindowCenter" MaxWidth="70%" />
        <ContentCollection>
            <dx:PopupControlContentControl>


                <dx:ASPxFormLayout runat="server" ID="ASPxFormLayout2" CssClass="formLayout" Font-Size="Small" Theme="DevEx">
                    <SettingsAdaptivity AdaptivityMode="SingleColumnWindowLimit" SwitchToSingleColumnAtWindowInnerWidth="700" />
                    <Items>
                        <dx:LayoutGroup Caption="Create New Role" ColCount="1" GroupBoxDecoration="HeadingLine" UseDefaultPaddings="false" Paddings-PaddingTop="10" Paddings-PaddingLeft="8pc" Paddings-PaddingRight="15pc">
                            <Paddings PaddingTop="10px"></Paddings>
                            <GroupBoxStyle>
                                <Caption Font-Bold="true" Font-Size="16" />
                            </GroupBoxStyle>
                            <Items>
                                <dx:LayoutItem Caption="Application :" Paddings-PaddingTop="20px">
                                    <LayoutItemNestedControlCollection>
                                        <dx:LayoutItemNestedControlContainer>
                                            <dx:ASPxComboBox ID="Application" runat="server" ValueType="System.Guid" Font-Size="Small">
                                                <ValidationSettings RequiredField-IsRequired="true" Display="Dynamic">
                                                    <RequiredField IsRequired="True"></RequiredField>
                                                </ValidationSettings>
                                            </dx:ASPxComboBox>
                                        </dx:LayoutItemNestedControlContainer>
                                    </LayoutItemNestedControlCollection>
                                    <Paddings PaddingTop="20px"></Paddings>
                                </dx:LayoutItem>
                                <dx:LayoutItem Caption="Role Name :" Paddings-PaddingTop="20px">
                                    <LayoutItemNestedControlCollection>
                                        <dx:LayoutItemNestedControlContainer>
                                            <dx:ASPxTextBox ID="RoleName" runat="server" Font-Size="Small"></dx:ASPxTextBox>
                                        </dx:LayoutItemNestedControlContainer>
                                    </LayoutItemNestedControlCollection>

                                    <Paddings PaddingTop="20px"></Paddings>
                                </dx:LayoutItem>
                                <dx:LayoutItem Caption="LoweredRoleName :" Paddings-PaddingTop="20px">
                                    <LayoutItemNestedControlCollection>
                                        <dx:LayoutItemNestedControlContainer>
                                            <dx:ASPxTextBox ID="LoweredRoleName" runat="server" Font-Size="Small"></dx:ASPxTextBox>
                                        </dx:LayoutItemNestedControlContainer>
                                    </LayoutItemNestedControlCollection>
                                    <Paddings PaddingTop="20px"></Paddings>
                                </dx:LayoutItem>
                                <dx:LayoutItem Caption="Description :" Paddings-PaddingTop="20px">
                                    <LayoutItemNestedControlCollection>
                                        <dx:LayoutItemNestedControlContainer>
                                            <dx:ASPxTextBox ID="Description" runat="server" Font-Size="Small"></dx:ASPxTextBox>
                                        </dx:LayoutItemNestedControlContainer>
                                    </LayoutItemNestedControlCollection>
                                    <Paddings PaddingTop="20px"></Paddings>
                                </dx:LayoutItem>
                                <dx:LayoutItem Caption="" Paddings-PaddingTop="20px">
                                    <LayoutItemNestedControlCollection>
                                        <dx:LayoutItemNestedControlContainer>
                                            <dx:ASPxButton ID="bCreate" runat="server" Text="Create" Width="100" Theme="Metropolis" OnClick="bCreate_Click">
                                            </dx:ASPxButton>
                                        </dx:LayoutItemNestedControlContainer>
                                    </LayoutItemNestedControlCollection>
                                    <Paddings PaddingTop="20px"></Paddings>
                                </dx:LayoutItem>

                            </Items>
                        </dx:LayoutGroup>
                    </Items>
                </dx:ASPxFormLayout>




            </dx:PopupControlContentControl>
        </ContentCollection>


        <FooterTemplate>
            <dx:ASPxFormLayout runat="server" ID="footerFormLayout" Width="100%" CssClass="clearPaddings">
                <Styles LayoutItem-CssClass="clearPaddings" LayoutGroup-CssClass="clearPaddings" />
                <Items>
                    <dx:LayoutGroup GroupBoxDecoration="None">
                        <Paddings Padding="0" />
                        <Items>
                            <dx:LayoutItem ShowCaption="False">
                                <LayoutItemNestedControlCollection>
                                    <dx:LayoutItemNestedControlContainer>
                                        <div class="buttonsContainer">
                                            <dx:ASPxButton ID="btnCancel" runat="server" CssClass="cancelButton" Text="Cancel" AutoPostBack="false" Width="100" OnClick="btnCancel_Click">
                                                <ClientSideEvents Click="function(s, e) { modal1.Hide(); }" />
                                                <Image IconID="actions_cancel_16x16"></Image>

                                            </dx:ASPxButton>
                                            <%--        <dx:ASPxButton ID="SaveActivity" runat="server" Text="Save" OnClick="SaveActivity_Click" AutoPostBack="true" UseSubmitBehavior="false">
                                                <Image IconID="save_saveall_16x16"></Image>

                                            </dx:ASPxButton>--%>
                                        </div>
                                    </dx:LayoutItemNestedControlContainer>
                                </LayoutItemNestedControlCollection>
                            </dx:LayoutItem>

                        </Items>
                    </dx:LayoutGroup>
                </Items>
            </dx:ASPxFormLayout>
        </FooterTemplate>


    </dx:ASPxPopupControl>
    <dx:ASPxFormLayout runat="server" ID="ASPxFormLayout1" CssClass="formLayout" Font-Size="Small" Theme="Default">
        <SettingsAdaptivity AdaptivityMode="SingleColumnWindowLimit" SwitchToSingleColumnAtWindowInnerWidth="700" />
        <Items>
            <dx:LayoutGroup Caption="Roles List" ColCount="1" GroupBoxDecoration="HeadingLine" UseDefaultPaddings="false" Paddings-PaddingTop="10">
                <Paddings PaddingTop="10px"></Paddings>

                <GroupBoxStyle>
                    <Caption Font-Bold="true" Font-Size="16" />
                </GroupBoxStyle>

                <Items>
                    <dx:LayoutItem Caption="">
                        <LayoutItemNestedControlCollection>
                            <dx:LayoutItemNestedControlContainer>
                                <dx:ASPxGridView ID="GridView" runat="server" Theme="DevEx" Width="100%"
                                    KeyFieldName="RoleId" Font-Size="Small" AutoGenerateColumns="False">
                                    <Settings ShowFilterRow="True" ShowGroupPanel="True" ShowHeaderFilterButton="True" />
                                    <SettingsPopup>
                                        <FilterControl AutoUpdatePosition="False"></FilterControl>
                                    </SettingsPopup>
                                    <SettingsSearchPanel Visible="True" />
                                    <Toolbars>
                                        <dx:GridViewToolbar>
                                            <SettingsAdaptivity Enabled="true" EnableCollapseRootItemsToIcons="true" />
                                            <Items>
                                                <dx:GridViewToolbarItem Command="ExportToPdf" />
                                                <dx:GridViewToolbarItem Command="ExportToXls" />
                                                <dx:GridViewToolbarItem Command="ExportToDocx" />
                                            </Items>
                                        </dx:GridViewToolbar>
                                        <dx:GridViewToolbar Position="Top" ItemAlign="Left">
                                            <Items>
                                                <dx:GridViewToolbarItem Command="ShowCustomizationDialog" />
                                            </Items>
                                        </dx:GridViewToolbar>
                                    </Toolbars>
                                    <Columns>

                                        <%--   <dx:GridViewCommandColumn ShowClearFilterButton="True" ShowDeleteButton="false" ShowEditButton="false" VisibleIndex="0">
                                        </dx:GridViewCommandColumn>
                                           <dx:GridViewDataColumn VisibleIndex="0" Caption="#">
                                            <DataItemTemplate>
                                            
                                            </DataItemTemplate>
                                        </dx:GridViewDataColumn>--%>
                                        <dx:GridViewDataTextColumn FieldName="RoleId"  Caption="RoleId"></dx:GridViewDataTextColumn>
                                        <dx:GridViewDataTextColumn FieldName="aspnet_Applications.ApplicationName"  Caption="Application Name"></dx:GridViewDataTextColumn>
                                        <dx:GridViewDataTextColumn FieldName="RoleName"  Caption="Role Name"></dx:GridViewDataTextColumn>
                                        <dx:GridViewDataTextColumn FieldName="LoweredRoleName"  Caption="Lowered Role Name"></dx:GridViewDataTextColumn>
                                        <dx:GridViewDataTextColumn FieldName="Description"  Caption="Description"></dx:GridViewDataTextColumn>
                                    </Columns>
                                    <%--                               <ClientSideEvents RowClick="function OnRowClick(s, e) {
    var visibleIndex = e.visibleIndex;
    var key = s.GetRowKey(visibleIndex);
    window.location.href = &quot;TicketDetails.aspx?ID=&quot; + key;
}
" />--%>
                                    <SettingsCustomizationDialog Enabled="true" />
                                    <Settings ShowGroupPanel="True" ShowFooter="True" ShowFilterRow="True" />
                                    <SettingsExport EnableClientSideExportAPI="true" ExcelExportMode="WYSIWYG" />
                                    <GroupSummary>
                                        <dx:ASPxSummaryItem FieldName="ProductAmount" SummaryType="Sum" />
                                        <dx:ASPxSummaryItem FieldName="CompanyName" SummaryType="Count" />
                                    </GroupSummary>
                                    <TotalSummary>
                                        <dx:ASPxSummaryItem FieldName="CompanyName" SummaryType="Count" />
                                        <dx:ASPxSummaryItem FieldName="ProductAmount" SummaryType="Sum" />
                                    </TotalSummary>
                                </dx:ASPxGridView>

                            </dx:LayoutItemNestedControlContainer>
                        </LayoutItemNestedControlCollection>
                    </dx:LayoutItem>


                </Items>
            </dx:LayoutGroup>
        </Items>
    </dx:ASPxFormLayout>


</asp:Content>
