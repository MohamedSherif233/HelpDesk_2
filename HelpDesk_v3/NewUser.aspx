<%@ Page Title="" Language="C#" MasterPageFile="~/HDAdmin.Master" AutoEventWireup="true" CodeBehind="NewUser.aspx.cs" Inherits="HelpDesk_v3.NewUser" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
           <dx:ASPxFormLayout ID="formLayout" runat="server" CssClass="formLayout2" Font-Size="Small" Font-Bold="true" BackColor="#5b92af" ForeColor="White" Width="70%"  Theme="DevEx" RightToLeft="True">
                      
           <Items>

                                <dx:LayoutItem Caption="اسم  المستخدم" >
                                    <LayoutItemNestedControlCollection>
                                        <dx:LayoutItemNestedControlContainer runat="server"  >
                                            <dx:ASPxTextBox ID="txtUsername" runat="server"  Width="50%" Theme="DevEx"  />
                                        </dx:LayoutItemNestedControlContainer>
                                    </LayoutItemNestedControlCollection>
                                </dx:LayoutItem>
                                <dx:LayoutItem Caption="اسم كامل">
                                            <LayoutItemNestedControlCollection>
                                      <dx:LayoutItemNestedControlContainer runat="server" >
                                       <dx:ASPxTextBox ID="txtFullName" runat="server" Theme="DevEx" Width="50%"/>
                               </dx:LayoutItemNestedControlContainer>
                                  </LayoutItemNestedControlCollection>
                             </dx:LayoutItem>

                                <dx:LayoutItem Caption="كلمة السر">
                                    <LayoutItemNestedControlCollection>
                                        <dx:LayoutItemNestedControlContainer runat="server">
                                            <dx:ASPxTextBox ID="txtPassword" runat="server" Password="true"  Theme="DevEx" Width="50%" />
                                        </dx:LayoutItemNestedControlContainer>
                                    </LayoutItemNestedControlCollection>
                                </dx:LayoutItem>

                                <dx:LayoutItem Caption="البريد الالكتوني">
                                    <LayoutItemNestedControlCollection>
                                        <dx:LayoutItemNestedControlContainer runat="server">
                                            <dx:ASPxTextBox ID="txtEmail" runat="server" Theme="DevEx"  Width="50%"/>
                                        </dx:LayoutItemNestedControlContainer>
                                    </LayoutItemNestedControlCollection>
                                </dx:LayoutItem>

                                <dx:LayoutItem Caption="سؤال الأمان">
                                    <LayoutItemNestedControlCollection>
                                        <dx:LayoutItemNestedControlContainer runat="server">
                                            <dx:ASPxTextBox ID="txtQuestion" runat="server" Width="50%"  Theme="DevEx"/>
                                        </dx:LayoutItemNestedControlContainer>
                                    </LayoutItemNestedControlCollection>
                                </dx:LayoutItem>

                                <dx:LayoutItem Caption="إجابة سؤال الأمان">
                                    <LayoutItemNestedControlCollection>
                                        <dx:LayoutItemNestedControlContainer runat="server">
                                            <dx:ASPxTextBox ID="txtAnswer" runat="server" Width="50%" Theme="DevEx" />
                                        </dx:LayoutItemNestedControlContainer>
                                    </LayoutItemNestedControlCollection>
                                </dx:LayoutItem>

                                <dx:EmptyLayoutItem />

                                <dx:LayoutItem ShowCaption="False">
                                    <LayoutItemNestedControlCollection>
                                        <dx:LayoutItemNestedControlContainer runat="server">
                                            <dx:ASPxButton ID="btnCreateUser" runat="server" Theme="DevEx" Text="👤 إنشاء مستخدم" AutoPostBack="true" OnClick="btnCreateUser_Click" />
                                        </dx:LayoutItemNestedControlContainer>
                                    </LayoutItemNestedControlCollection>
                                </dx:LayoutItem>

                                <dx:LayoutItem ShowCaption="False">
                                    <LayoutItemNestedControlCollection>
                                        <dx:LayoutItemNestedControlContainer runat="server">
                                            <dx:ASPxLabel ID="lblResult" runat="server" ForeColor="Red" />
                                        </dx:LayoutItemNestedControlContainer>
                                    </LayoutItemNestedControlCollection>
                                </dx:LayoutItem>
                            </Items>
                        </dx:ASPxFormLayout>

</asp:Content>
