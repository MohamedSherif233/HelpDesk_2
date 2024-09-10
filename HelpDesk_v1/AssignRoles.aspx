<%@ Page Title="" Language="C#" MasterPageFile="~/Admin.Master" AutoEventWireup="true" CodeBehind="AssignRoles.aspx.cs" Inherits="HelpDesk_v1.AssignRoles" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

        <dx:ASPxFormLayout runat="server" ID="ASPxFormLayout2" CssClass="formLayout" Font-Size="Small" Theme="DevEx">
                    <SettingsAdaptivity AdaptivityMode="SingleColumnWindowLimit" SwitchToSingleColumnAtWindowInnerWidth="700" />
                    <Items>
                        <dx:LayoutGroup Caption="Assign Roles" ColCount="1" GroupBoxDecoration="HeadingLine" UseDefaultPaddings="false" Paddings-PaddingTop="10" Paddings-PaddingLeft="8pc" Paddings-PaddingRight="15pc">
                            <Paddings PaddingTop="10px"></Paddings>
                            <GroupBoxStyle>
                                <Caption Font-Bold="true" Font-Size="16" />
                            </GroupBoxStyle>
                            <Items>
                                <dx:LayoutItem Caption="User :" Paddings-PaddingTop="20px">
                                    <LayoutItemNestedControlCollection>
                                        <dx:LayoutItemNestedControlContainer>
                                            <dx:ASPxComboBox ID="User" runat="server" ValueType="System.Guid" Font-Size="Small">
                                                <ValidationSettings RequiredField-IsRequired="true" Display="Dynamic">
                                                    <RequiredField IsRequired="True"></RequiredField>
                                                </ValidationSettings>
                                            </dx:ASPxComboBox>
                                        </dx:LayoutItemNestedControlContainer>
                                    </LayoutItemNestedControlCollection>
                                    <Paddings PaddingTop="20px"></Paddings>
                                </dx:LayoutItem>
                                <dx:LayoutItem Caption="Role :" Paddings-PaddingTop="20px">
                                    <LayoutItemNestedControlCollection>
                                        <dx:LayoutItemNestedControlContainer>
                                                    <dx:ASPxComboBox ID="Role" runat="server" ValueType="System.Guid" Font-Size="Small">
                                                <ValidationSettings RequiredField-IsRequired="true" Display="Dynamic">
                                                    <RequiredField IsRequired="True"></RequiredField>
                                                </ValidationSettings>
                                            </dx:ASPxComboBox>
                                        </dx:LayoutItemNestedControlContainer>
                                    </LayoutItemNestedControlCollection>
                                    <Paddings PaddingTop="20px"></Paddings>
                                </dx:LayoutItem>
                       
                     
                                <dx:LayoutItem Caption="" Paddings-PaddingTop="20px">
                                    <LayoutItemNestedControlCollection>
                                        <dx:LayoutItemNestedControlContainer>
                                            <dx:ASPxButton ID="bSave" runat="server" Text="Save" Width="100" Theme="Metropolis" OnClick="bSave_Click">
                                            </dx:ASPxButton>
                                        </dx:LayoutItemNestedControlContainer>
                                    </LayoutItemNestedControlCollection>
                                    <Paddings PaddingTop="20px"></Paddings>
                                </dx:LayoutItem>

                            </Items>
                        </dx:LayoutGroup>
                    </Items>
                </dx:ASPxFormLayout>
</asp:Content>
