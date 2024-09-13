<%@ Page Title="" Language="C#" MasterPageFile="~/HD.Master" AutoEventWireup="true" CodeBehind="Users.aspx.cs" Inherits="HelpDesk_v2.Users" %>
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
        <dx:ASPxButton ID="CreateNewUser" runat="server" Text="Create New User" OnClick="CreateNewUser_Click" Theme="Metropolis">
            <Image IconID="iconbuilder_actions_user_svg_16x16"></Image>
        </dx:ASPxButton>
    </div>



    <dx:ASPxPopupControl ID="PopupControl" runat="server" ShowOnPageLoad="false" ClientInstanceName="modal1" HeaderText="Create User" CloseOnEscape="false" CloseAction="CloseButton" ShowFooter="true" Font-Size="Small">
        <ContentStyle Paddings-Padding="0" Paddings-PaddingTop="12">
            <Paddings Padding="0px" PaddingTop="12px"></Paddings>
        </ContentStyle>
        <SettingsAdaptivity Mode="Always" VerticalAlign="WindowCenter" MaxWidth="70%" />
        <ContentCollection>
            <dx:PopupControlContentControl>


                <dx:ASPxFormLayout runat="server" ID="ASPxFormLayout2" CssClass="formLayout" Font-Size="Small" Theme="DevEx">
                    <SettingsAdaptivity AdaptivityMode="SingleColumnWindowLimit" SwitchToSingleColumnAtWindowInnerWidth="700" />
                    <Items>
                        <dx:LayoutGroup Caption="Create New User" ColCount="1" GroupBoxDecoration="HeadingLine" UseDefaultPaddings="false" Paddings-PaddingTop="10" Paddings-PaddingLeft="8pc" Paddings-PaddingRight="15pc">
                            <Paddings PaddingTop="10px"></Paddings>
                            <GroupBoxStyle>
                                <Caption Font-Bold="true" Font-Size="16" />
                            </GroupBoxStyle>
                            <Items>
                          <%--      <dx:LayoutItem Caption="Full Name:" Paddings-PaddingTop="20px">
                                    <LayoutItemNestedControlCollection>
                                        <dx:LayoutItemNestedControlContainer>
                                            <dx:ASPxTextBox ID="txtFullName" runat="server" Font-Size="Small"></dx:ASPxTextBox>
                                        </dx:LayoutItemNestedControlContainer>
                                    </LayoutItemNestedControlCollection>
                                    <Paddings PaddingTop="20px"></Paddings>
                                </dx:LayoutItem>--%>

                                <dx:LayoutItem Caption="User Name :" Paddings-PaddingTop="20px">
                                    <LayoutItemNestedControlCollection>
                                        <dx:LayoutItemNestedControlContainer>
                                            <dx:ASPxTextBox ID="txtUserName" runat="server" Font-Size="Small"></dx:ASPxTextBox>
                                        </dx:LayoutItemNestedControlContainer>
                                    </LayoutItemNestedControlCollection>
                                    <Paddings PaddingTop="20px"></Paddings>
                                </dx:LayoutItem>
                                <dx:LayoutItem Caption="Password :" Paddings-PaddingTop="20px">
                                    <LayoutItemNestedControlCollection>
                                        <dx:LayoutItemNestedControlContainer>
                                            <dx:ASPxTextBox ID="txtPwd" runat="server" Password="true" Font-Size="Small"></dx:ASPxTextBox>
                                        </dx:LayoutItemNestedControlContainer>
                                    </LayoutItemNestedControlCollection>
                                    <Paddings PaddingTop="20px"></Paddings>
                                </dx:LayoutItem>
                                <dx:LayoutItem Caption="Confirm Password :" Paddings-PaddingTop="20px">
                                    <LayoutItemNestedControlCollection>
                                        <dx:LayoutItemNestedControlContainer>
                                            <dx:ASPxTextBox ID="txtCnfPwd" runat="server" Password="true" Font-Size="Small"></dx:ASPxTextBox>
                                        </dx:LayoutItemNestedControlContainer>
                                    </LayoutItemNestedControlCollection>
                                    <Paddings PaddingTop="20px"></Paddings>
                                </dx:LayoutItem>
                                <dx:LayoutItem Caption="Email :" Paddings-PaddingTop="20px">
                                    <LayoutItemNestedControlCollection>
                                        <dx:LayoutItemNestedControlContainer>
                                            <dx:ASPxTextBox ID="txtEmail" runat="server" Font-Size="Small"></dx:ASPxTextBox>
                                        </dx:LayoutItemNestedControlContainer>
                                    </LayoutItemNestedControlCollection>
                                    <Paddings PaddingTop="20px"></Paddings>
                                </dx:LayoutItem>
                                <dx:LayoutItem Caption="Security Question :" Paddings-PaddingTop="20px">
                                    <LayoutItemNestedControlCollection>
                                        <dx:LayoutItemNestedControlContainer>
                                            <dx:ASPxTextBox ID="txtQuestion" runat="server" Font-Size="Small"></dx:ASPxTextBox>
                                        </dx:LayoutItemNestedControlContainer>
                                    </LayoutItemNestedControlCollection>
                                    <Paddings PaddingTop="20px"></Paddings>
                                </dx:LayoutItem>
                                <dx:LayoutItem Caption="Security Answer :" Paddings-PaddingTop="20px">
                                    <LayoutItemNestedControlCollection>
                                        <dx:LayoutItemNestedControlContainer>
                                            <dx:ASPxTextBox ID="txtAnswer" runat="server" Font-Size="Small"></dx:ASPxTextBox>
                                        </dx:LayoutItemNestedControlContainer>
                                    </LayoutItemNestedControlCollection>
                                    <Paddings PaddingTop="20px"></Paddings>
                                </dx:LayoutItem>
                                <dx:LayoutItem Caption="" Paddings-PaddingTop="20px">
                                    <LayoutItemNestedControlCollection>
                                        <dx:LayoutItemNestedControlContainer>
                                            <dx:ASPxButton ID="btnSubmit" runat="server" Text="Create User" OnClick="btnSubmit_Click" Font-Size="Small">
                                            </dx:ASPxButton>
                                        </dx:LayoutItemNestedControlContainer>
                                    </LayoutItemNestedControlCollection>
                                    <Paddings PaddingTop="20px"></Paddings>
                                </dx:LayoutItem>
                                <dx:LayoutItem Caption="" Width="100%" Paddings-PaddingTop="20px">
                                    <LayoutItemNestedControlCollection>
                                        <dx:LayoutItemNestedControlContainer>
                                            <dx:ASPxLabel ID="lblResult" runat="server" Text="" Font-Size="Small"></dx:ASPxLabel>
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
            <dx:LayoutGroup Caption="Users List" ColCount="1" GroupBoxDecoration="HeadingLine" UseDefaultPaddings="false" Paddings-PaddingTop="10">
                <Paddings PaddingTop="10px"></Paddings>

                <GroupBoxStyle>
                    <Caption Font-Bold="true" Font-Size="16" />
                </GroupBoxStyle>

                <Items>
                    <dx:LayoutItem Caption="">
                        <LayoutItemNestedControlCollection>
                            <dx:LayoutItemNestedControlContainer>
                                <dx:ASPxGridView ID="GridView" runat="server" Theme="DevEx" Width="100%"
                                    KeyFieldName="UserId" Font-Size="X-Small" AutoGenerateColumns="False">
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
                                        <dx:GridViewDataTextColumn FieldName="UserId" Caption="UserId"></dx:GridViewDataTextColumn>
                                        <dx:GridViewDataTextColumn FieldName="aspnet_Applications.ApplicationName" Caption="Application Name"></dx:GridViewDataTextColumn>
                                          <dx:GridViewDataTextColumn FieldName="FullName" Caption="Full Name"></dx:GridViewDataTextColumn>
                                        <dx:GridViewDataTextColumn FieldName="UserName" Caption="User Name"></dx:GridViewDataTextColumn>
                                        <dx:GridViewDataTextColumn FieldName="LoweredUserName" Caption="Lowered User Name"></dx:GridViewDataTextColumn>
                                        <dx:GridViewDataTextColumn FieldName="MobileAlias" Caption="MobileAlias"></dx:GridViewDataTextColumn>
                                        <dx:GridViewDataTextColumn FieldName="IsAnonymous" Caption="IsAnonymous"></dx:GridViewDataTextColumn>
                                        <dx:GridViewDataTextColumn FieldName="LastActivityDate" Caption="Last Activity Date"></dx:GridViewDataTextColumn>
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
