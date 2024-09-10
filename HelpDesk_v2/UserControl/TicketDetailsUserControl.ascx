<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="TicketDetailsUserControl.ascx.cs" Inherits="HelpDesk_v1.UserControl.TicketDetailsUserControl" %>
<<<<<<< HEAD


<script src="https://cdn.jsdelivr.net/npm/sweetalert2@10"></script>
<script src="https://cdn.jsdelivr.net/npm/sweetalert2@12"></script>


<div style="background-color: gainsboro; width: 100%">
    <dx:ASPxButton ID="bUpdateTicket" runat="server" Text="Update" Width="100" Theme="Metropolis" OnClick="bUpdateTicket_Click">
        <Image IconID="dashboards_updatedataextract_svg_16x16">
        </Image>
    </dx:ASPxButton>

    <dx:ASPxButton ID="bTicketComplete" runat="server" Text="Complete" Width="100" Theme="Metropolis" OnClick="bTicketComplete_Click">
=======
<%@ Register Assembly="DevExpress.Web.ASPxHtmlEditor.v21.2, Version=21.2.3.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web.ASPxHtmlEditor" TagPrefix="dx" %>

<script src="../Content/js/sweetalert/JavaScript.js"></script>


<div style="background-color: gainsboro; width: 100%">


    <dx:ASPxButton ID="bTicketComplete" runat="server" Text="Complete"  Font-Size="XX-Small" Width="80" Theme="Metropolis" OnClick="bTicketComplete_Click" Enabled="false" >
>>>>>>> 1685cb1ead13f68a88db1977af778fbc9c58aff1
        <Image IconID="outlookinspired_markcomplete_svg_16x16">
        </Image>
    </dx:ASPxButton>

<<<<<<< HEAD
    <dx:ASPxButton ID="bTicketCancel" runat="server" Text="Cancel" Width="100" Theme="Metropolis" OnClick="bTicketCancel_Click">
        <Image IconID="outlookinspired_cancel_svg_16x16">
        </Image>
    </dx:ASPxButton>
=======
    <dx:ASPxButton ID="bTicketCancel" runat="server" Text="Cancel"  Font-Size="XX-Small" Width="80" Theme="Metropolis" OnClick="bTicketCancel_Click" Enabled="false" >
        <Image IconID="outlookinspired_cancel_svg_16x16">
        </Image>
    </dx:ASPxButton>
         <dx:ASPxButton ID="PrintTicket" runat="server" Text="Print"  Font-Size="XX-Small" Width="80" Theme="Metropolis" OnClick="PrintTicket_Click">
                <Image IconID="print_print_16x16" />
            </dx:ASPxButton>
>>>>>>> 1685cb1ead13f68a88db1977af778fbc9c58aff1
</div>
<hr style="background-color: orangered; color: orangered; height: 3px" />
<br />


<<<<<<< HEAD
<dx:ASPxPageControl ID="ASPxPageControl1" runat="server" Width="100%" Height="350px"
    CssClass="dxtcFixed dxtcAligned horizontal-center-aligned" TabAlign="Justify" ActiveTabIndex="1" EnableTabScrolling="True" Theme="Metropolis">
=======
<dx:ASPxPageControl ID="ASPxPageControl1" runat="server"  Font-Size="XX-Small" Width="100%" Height="350px"
    CssClass="dxtcFixed dxtcAligned horizontal-center-aligned" TabAlign="Justify" ActiveTabIndex="0" EnableTabScrolling="True" Theme="Metropolis"  >
>>>>>>> 1685cb1ead13f68a88db1977af778fbc9c58aff1
    <TabStyle Paddings-PaddingLeft="50px" Paddings-PaddingRight="50px">
        <Paddings PaddingLeft="50px" PaddingRight="50px"></Paddings>
    </TabStyle>
    <ContentStyle>
        <Paddings PaddingLeft="20px" />
    </ContentStyle>

    <TabPages>
        <dx:TabPage Text="Ticket Information">
            <ActiveTabStyle BackColor="Black">
            </ActiveTabStyle>
            <ContentCollection>
                <dx:ContentControl ID="ContentControl1" runat="server">
<<<<<<< HEAD
                    <dx:ASPxFormLayout runat="server" ID="formLayout" CssClass="formLayout" Font-Size="Small" Theme="Default">
                        <SettingsAdaptivity AdaptivityMode="SingleColumnWindowLimit" SwitchToSingleColumnAtWindowInnerWidth="700" />
                        <Items>
                            <dx:LayoutGroup Caption="Ticket" ColCount="2" GroupBoxDecoration="HeadingLine" UseDefaultPaddings="false" Paddings-PaddingTop="10">
=======
                    <dx:ASPxFormLayout runat="server" ID="formLayout" CssClass="formLayout"  Font-Size="XX-Small" Theme="Default">
                        <SettingsAdaptivity AdaptivityMode="SingleColumnWindowLimit" SwitchToSingleColumnAtWindowInnerWidth="700" />
                        <Items>
                            <dx:LayoutGroup Caption="Ticket" ColCount="3" GroupBoxDecoration="HeadingLine" UseDefaultPaddings="false" Paddings-PaddingTop="10">
>>>>>>> 1685cb1ead13f68a88db1977af778fbc9c58aff1
                                <Paddings PaddingTop="10px"></Paddings>
                                <GroupBoxStyle>
                                    <Caption Font-Bold="true" Font-Size="16" />
                                </GroupBoxStyle>
                                <Items>
                                    <dx:LayoutItem Caption="Ticket NO :" Paddings-PaddingTop="20px">
                                        <LayoutItemNestedControlCollection>
                                            <dx:LayoutItemNestedControlContainer>
<<<<<<< HEAD
                                                <dx:ASPxTextBox runat="server" ID="Ticket_NO" ReadOnly="true" Border-BorderStyle="None" Font-Size="Small">
=======
                                                <dx:ASPxTextBox runat="server" ID="Ticket_NO" ReadOnly="true" Border-BorderStyle="None"  Font-Size="XX-Small">
>>>>>>> 1685cb1ead13f68a88db1977af778fbc9c58aff1
                                                    <Border BorderStyle="None"></Border>
                                                </dx:ASPxTextBox>
                                            </dx:LayoutItemNestedControlContainer>
                                        </LayoutItemNestedControlCollection>

                                        <Paddings PaddingTop="20px"></Paddings>
                                    </dx:LayoutItem>
                                    <dx:LayoutItem Caption="State :" Paddings-PaddingTop="20px">
                                        <LayoutItemNestedControlCollection>
                                            <dx:LayoutItemNestedControlContainer>
<<<<<<< HEAD
                                                <dx:ASPxComboBox ID="State" runat="server" ValueType="System.Guid" Font-Size="Small">
                                                    <ValidationSettings RequiredField-IsRequired="true" Display="Dynamic">
                                                        <RequiredField IsRequired="True"></RequiredField>
                                                    </ValidationSettings>
                                                </dx:ASPxComboBox>
=======
                                                   <dx:ASPxTextBox runat="server" ID="State" ReadOnly="true" Border-BorderStyle="None"  Font-Size="XX-Small">
                                                    <Border BorderStyle="None"></Border>
                                                </dx:ASPxTextBox>
>>>>>>> 1685cb1ead13f68a88db1977af778fbc9c58aff1
                                            </dx:LayoutItemNestedControlContainer>
                                        </LayoutItemNestedControlCollection>

                                        <Paddings PaddingTop="20px"></Paddings>
                                    </dx:LayoutItem>
                                    <dx:LayoutItem Caption="Created By :" Paddings-PaddingTop="20px">
                                        <LayoutItemNestedControlCollection>
                                            <dx:LayoutItemNestedControlContainer>
<<<<<<< HEAD
                                                <dx:ASPxTextBox runat="server" ID="CreatedBy" ReadOnly="true" Border-BorderStyle="None" Font-Size="Small">
<Border BorderStyle="None"></Border>
                                                </dx:ASPxTextBox>
                                            </dx:LayoutItemNestedControlContainer>
                                        </LayoutItemNestedControlCollection>

                                        <Paddings PaddingTop="20px"></Paddings>
                                    </dx:LayoutItem>

                                           <dx:LayoutItem Caption="Created Date :"  >
                    <LayoutItemNestedControlCollection>
                        <dx:LayoutItemNestedControlContainer>
                            <dx:ASPxTextBox runat="server" ID="CreatedDate" ReadOnly="true" Border-BorderStyle="None" Font-Size="Small">
                                <Border BorderStyle="None"></Border>
                            </dx:ASPxTextBox>
                        </dx:LayoutItemNestedControlContainer>
                    </LayoutItemNestedControlCollection>
                    <Paddings PaddingTop="20px"></Paddings>
                </dx:LayoutItem>
=======
                                                <dx:ASPxTextBox runat="server" ID="CreatedBy" ReadOnly="true" Border-BorderStyle="None"  Font-Size="XX-Small">
                                                 <Border BorderStyle="None"></Border>
                                                </dx:ASPxTextBox>
                                            </dx:LayoutItemNestedControlContainer>
                                        </LayoutItemNestedControlCollection>
                                        <Paddings PaddingTop="20px"></Paddings>
                                        </dx:LayoutItem>

                                           <dx:LayoutItem Caption="Created Date :"  >
                                           <LayoutItemNestedControlCollection>
                                           <dx:LayoutItemNestedControlContainer>
                                           <dx:ASPxTextBox runat="server" ID="CreatedOn" ReadOnly="true" Border-BorderStyle="None"  Font-Size="XX-Small">
                                           <Border BorderStyle="None"></Border>
                                           </dx:ASPxTextBox>
                                           </dx:LayoutItemNestedControlContainer>
                                           </LayoutItemNestedControlCollection>
                                           <Paddings PaddingTop="20px"></Paddings>
                                           </dx:LayoutItem>
>>>>>>> 1685cb1ead13f68a88db1977af778fbc9c58aff1



                               <dx:LayoutItem Caption="Modify By :" >
                    <LayoutItemNestedControlCollection>
                        <dx:LayoutItemNestedControlContainer>
<<<<<<< HEAD
                            <dx:ASPxTextBox runat="server" ID="ModifyBy" ReadOnly="true" Border-BorderStyle="None" Font-Size="Small">
=======
                            <dx:ASPxTextBox runat="server" ID="ModifyBy" ReadOnly="true" Border-BorderStyle="None"  Font-Size="XX-Small">
>>>>>>> 1685cb1ead13f68a88db1977af778fbc9c58aff1
                                <Border BorderStyle="None"></Border>
                            </dx:ASPxTextBox>
                        </dx:LayoutItemNestedControlContainer>
                    </LayoutItemNestedControlCollection>
                    <Paddings PaddingTop="20px"></Paddings>
                </dx:LayoutItem>


                <dx:LayoutItem Caption="Modify Date :"  >
                    <LayoutItemNestedControlCollection>
                        <dx:LayoutItemNestedControlContainer>
<<<<<<< HEAD
                            <dx:ASPxTextBox runat="server" ID="ModifyDate" ReadOnly="true" Border-BorderStyle="None" Font-Size="Small">
=======
                            <dx:ASPxTextBox runat="server" ID="ModifyOn" ReadOnly="true" Border-BorderStyle="None"  Font-Size="XX-Small">
>>>>>>> 1685cb1ead13f68a88db1977af778fbc9c58aff1
                                <Border BorderStyle="None"></Border>
                            </dx:ASPxTextBox>
                        </dx:LayoutItemNestedControlContainer>
                    </LayoutItemNestedControlCollection>
                    <Paddings PaddingTop="20px"></Paddings>
                </dx:LayoutItem>
<<<<<<< HEAD
=======
                                                <dx:LayoutItem Caption="Requested By :" Paddings-PaddingTop="20px">
                    <LayoutItemNestedControlCollection>
                        <dx:LayoutItemNestedControlContainer>
                            <dx:ASPxComboBox ID="Requestedby" runat="server"   Font-Size="XX-Small" Enabled="false" >
                                <ValidationSettings RequiredField-IsRequired="true" Display="Dynamic">
                                    <RequiredField IsRequired="True"></RequiredField>
                                </ValidationSettings>
                            </dx:ASPxComboBox>

                        </dx:LayoutItemNestedControlContainer>
                    </LayoutItemNestedControlCollection>

                    <Paddings PaddingTop="20px"></Paddings>
                </dx:LayoutItem>
>>>>>>> 1685cb1ead13f68a88db1977af778fbc9c58aff1

                                    <dx:LayoutItem Caption="Business Unit :" Paddings-PaddingTop="20px">
                                        <LayoutItemNestedControlCollection>
                                            <dx:LayoutItemNestedControlContainer>
<<<<<<< HEAD
                                                <dx:ASPxComboBox ID="BusinessUnit" runat="server" ValueType="System.Guid" Font-Size="Small">
=======
                                                <dx:ASPxComboBox ID="BusinessUnit" runat="server"   Font-Size="XX-Small" Enabled="false" >
>>>>>>> 1685cb1ead13f68a88db1977af778fbc9c58aff1
                                                    <ValidationSettings RequiredField-IsRequired="true" Display="Dynamic">
                                                        <RequiredField IsRequired="True"></RequiredField>
                                                    </ValidationSettings>
                                                </dx:ASPxComboBox>

                                            </dx:LayoutItemNestedControlContainer>
                                        </LayoutItemNestedControlCollection>

                                        <Paddings PaddingTop="20px"></Paddings>
                                    </dx:LayoutItem>
                                    <dx:LayoutItem Caption="Department :" Paddings-PaddingTop="20px">
                                        <LayoutItemNestedControlCollection>
                                            <dx:LayoutItemNestedControlContainer>
<<<<<<< HEAD
                                                <dx:ASPxComboBox ID="Department" runat="server" ValueType="System.Guid" Font-Size="Small">
=======
                                                <dx:ASPxComboBox ID="Department" runat="server"   Font-Size="XX-Small"   Enabled="false">
>>>>>>> 1685cb1ead13f68a88db1977af778fbc9c58aff1
                                                    <ValidationSettings RequiredField-IsRequired="true" Display="Dynamic">
                                                        <RequiredField IsRequired="True"></RequiredField>
                                                    </ValidationSettings>
                                                </dx:ASPxComboBox>

                                            </dx:LayoutItemNestedControlContainer>
                                        </LayoutItemNestedControlCollection>

                                        <Paddings PaddingTop="20px"></Paddings>
                                    </dx:LayoutItem>
                                    <dx:LayoutItem Caption="To Department :" Paddings-PaddingTop="20px">
                                        <LayoutItemNestedControlCollection>
                                            <dx:LayoutItemNestedControlContainer>
<<<<<<< HEAD
                                                <dx:ASPxComboBox ID="ToDepartment" runat="server" ValueType="System.Guid" Font-Size="Small">
                                                    <ValidationSettings RequiredField-IsRequired="true" Display="Dynamic">
                                                        <RequiredField IsRequired="True"></RequiredField>
                                                    </ValidationSettings>
                                                    <Items>
                                                        <dx:ListEditItem Text="Digital Transformation" Value="Digital Transformation" />
                                                    </Items>
=======
                                                <dx:ASPxComboBox ID="ToDepartment" runat="server"  Font-Size="XX-Small" Enabled="false">
                                                    <ValidationSettings RequiredField-IsRequired="true" Display="Dynamic">
                                                        <RequiredField IsRequired="True"></RequiredField>
                                                    </ValidationSettings>
>>>>>>> 1685cb1ead13f68a88db1977af778fbc9c58aff1
                                                </dx:ASPxComboBox>
                                            </dx:LayoutItemNestedControlContainer>
                                        </LayoutItemNestedControlCollection>

                                        <Paddings PaddingTop="20px"></Paddings>
                                    </dx:LayoutItem>
                                    <dx:LayoutItem Caption="Priority :" Paddings-PaddingTop="20px">
                                        <LayoutItemNestedControlCollection>
                                            <dx:LayoutItemNestedControlContainer>
<<<<<<< HEAD
                                                <dx:ASPxComboBox ID="Priority" runat="server" ValueType="System.Guid" Font-Size="Small">
=======
                                                <dx:ASPxComboBox ID="Priority" runat="server"  Font-Size="XX-Small" Enabled="false">
>>>>>>> 1685cb1ead13f68a88db1977af778fbc9c58aff1
                                                    <ValidationSettings RequiredField-IsRequired="true" Display="Dynamic">
                                                        <RequiredField IsRequired="True"></RequiredField>
                                                    </ValidationSettings>
                                                </dx:ASPxComboBox>
                                            </dx:LayoutItemNestedControlContainer>
                                        </LayoutItemNestedControlCollection>

                                        <Paddings PaddingTop="20px"></Paddings>
                                    </dx:LayoutItem>
<<<<<<< HEAD

                                    <dx:LayoutItem Caption="Start Date :" Paddings-PaddingTop="20px">
                                        <LayoutItemNestedControlCollection>
                                            <dx:LayoutItemNestedControlContainer>
                                                <%--  <dx:ASPxDateEdit runat="server" ID="StartDate" DateOnError="Null" Font-Size="Small" EditFormat="Custom" EditFormatString="MM/dd/yyyy">
                                                   <ValidationSettings RequiredField-IsRequired="true" Display="Dynamic">
                                                        <RequiredField IsRequired="True"></RequiredField>
                                                    </ValidationSettings>
                                                </dx:ASPxDateEdit>--%>

                                                <dx:ASPxDateEdit runat="server" ID="StartDate" DateOnError="Null" Font-Size="Small" EditFormat="Custom" EditFormatString="dd/MM/yyyy hh:mm:ss tt">
=======
                                    <dx:LayoutItem Caption="Category :" Paddings-PaddingTop="20px">
    <LayoutItemNestedControlCollection>
        <dx:LayoutItemNestedControlContainer>
            <dx:ASPxComboBox ID="ddlCategory" 
                             runat="server" 
                              Font-Size="XX-Small"
                             AutoPostBack="true" 
                             OnSelectedIndexChanged="ddlCategory_SelectedIndexChanged" Enabled="false">
                <ValidationSettings RequiredField-IsRequired="true" Display="Dynamic">
                    <RequiredField IsRequired="True"></RequiredField>
                </ValidationSettings>
            </dx:ASPxComboBox>
        </dx:LayoutItemNestedControlContainer>
    </LayoutItemNestedControlCollection>
    <Paddings PaddingTop="20px"></Paddings>
</dx:LayoutItem>

<dx:LayoutItem Caption="SubCategory :" Paddings-PaddingTop="20px">
    <LayoutItemNestedControlCollection>
        <dx:LayoutItemNestedControlContainer>
            <dx:ASPxComboBox ID="ddlSubCategory" runat="server"  Font-Size="XX-Small" Enabled="false">
                <ValidationSettings RequiredField-IsRequired="true" Display="Dynamic">
                    <RequiredField IsRequired="True"></RequiredField>
                </ValidationSettings>
            </dx:ASPxComboBox>
        </dx:LayoutItemNestedControlContainer>
    </LayoutItemNestedControlCollection>
    <Paddings PaddingTop="20px"></Paddings>
</dx:LayoutItem>
                                    <dx:LayoutItem Caption="Start Date :" Paddings-PaddingTop="20px">
                                        <LayoutItemNestedControlCollection>
                                            <dx:LayoutItemNestedControlContainer>
                                     

                                                <dx:ASPxDateEdit runat="server" ID="StartDate" DateOnError="Null" Font-Size="XX-Small" EditFormat="Custom" EditFormatString="dd/MM/yyyy hh:mm:ss tt" Enabled="false">
>>>>>>> 1685cb1ead13f68a88db1977af778fbc9c58aff1
                                                    <TimeSectionProperties Visible="True" />
                                                </dx:ASPxDateEdit>
                                            </dx:LayoutItemNestedControlContainer>
                                        </LayoutItemNestedControlCollection>

                                        <Paddings PaddingTop="20px"></Paddings>
                                    </dx:LayoutItem>

                                    <dx:LayoutItem Caption="Due Date :" Paddings-PaddingTop="20px">
                                        <LayoutItemNestedControlCollection>
                                            <dx:LayoutItemNestedControlContainer>
<<<<<<< HEAD
                                                <dx:ASPxDateEdit runat="server" ID="DueDate" DateOnError="Null" Font-Size="Small" EditFormat="Custom" EditFormatString="dd/MM/yyyy hh:mm:ss tt">
=======
                                                <dx:ASPxDateEdit runat="server" ID="DueDate" DateOnError="Null"  Font-Size="XX-Small" EditFormat="Custom" EditFormatString="dd/MM/yyyy hh:mm:ss tt" Enabled="false">
>>>>>>> 1685cb1ead13f68a88db1977af778fbc9c58aff1
                                                    <TimeSectionProperties Visible="True" />
                                                </dx:ASPxDateEdit>
                                            </dx:LayoutItemNestedControlContainer>
                                        </LayoutItemNestedControlCollection>

                                        <Paddings PaddingTop="20px"></Paddings>
                                    </dx:LayoutItem>
                                    <dx:LayoutItem Caption="Took Time" Paddings-PaddingTop="20px">
                                        <LayoutItemNestedControlCollection>
                                            <dx:LayoutItemNestedControlContainer>
<<<<<<< HEAD
                                                <dx:ASPxLabel ID="Days" runat="server" Font-Size="Small"></dx:ASPxLabel>
                                                <dx:ASPxLabel ID="Hours" runat="server" Font-Size="Small"></dx:ASPxLabel>
                                                <dx:ASPxLabel ID="Minutes" runat="server" Font-Size="Small"></dx:ASPxLabel>
                                                <dx:ASPxLabel ID="Seconds" runat="server" Font-Size="Small"></dx:ASPxLabel>
=======
                                                <dx:ASPxLabel ID="Days" runat="server"  Font-Size="XX-Small"></dx:ASPxLabel>
                                                <dx:ASPxLabel ID="Hours" runat="server"  Font-Size="XX-Small"></dx:ASPxLabel>
                                                <dx:ASPxLabel ID="Minutes" runat="server"  Font-Size="XX-Small"></dx:ASPxLabel>
                                                <dx:ASPxLabel ID="Seconds" runat="server"  Font-Size="XX-Small"></dx:ASPxLabel>
>>>>>>> 1685cb1ead13f68a88db1977af778fbc9c58aff1
                                            </dx:LayoutItemNestedControlContainer>
                                        </LayoutItemNestedControlCollection>

                                        <Paddings PaddingTop="20px"></Paddings>
                                    </dx:LayoutItem>

<<<<<<< HEAD
                                         <dx:LayoutItem Caption="Assignee :"  Paddings-PaddingTop="20px">
                                        <LayoutItemNestedControlCollection>
                                            <dx:LayoutItemNestedControlContainer>
                                         <dx:ASPxComboBox ID="Assignee" runat="server" ValueType="System.Guid" Font-Size="Small">
                                               <%--     <ValidationSettings RequiredField-IsRequired="true" Display="Dynamic">
                                                        <RequiredField IsRequired="True"></RequiredField>
                                                    </ValidationSettings>--%>
                                                </dx:ASPxComboBox>

=======


                                          <dx:LayoutItem Caption="AssignTo :"  Paddings-PaddingTop="20px">
                                        <LayoutItemNestedControlCollection>
                                            <dx:LayoutItemNestedControlContainer>
                                              <dx:ASPxListBox ID="AssignToListBox" runat="server"  Font-Size="XX-Small"  Height="90px" EnableScrolling="True" Enabled="false"></dx:ASPxListBox>
>>>>>>> 1685cb1ead13f68a88db1977af778fbc9c58aff1
                                            </dx:LayoutItemNestedControlContainer>
                                        </LayoutItemNestedControlCollection>

                                        <Paddings PaddingTop="20px"></Paddings>
                                    </dx:LayoutItem>
                                    <dx:LayoutItem Caption="Subject :" Width="100%" Paddings-PaddingTop="20px">
                                        <LayoutItemNestedControlCollection>
                                            <dx:LayoutItemNestedControlContainer>
<<<<<<< HEAD
                                                <dx:ASPxTextBox runat="server" ID="Subject" Font-Size="Small">
=======
                                                <dx:ASPxTextBox runat="server" ID="Subject" Font-Size="XX-Small" Enabled="false">
>>>>>>> 1685cb1ead13f68a88db1977af778fbc9c58aff1
                                                    <ValidationSettings RequiredField-IsRequired="true" Display="Dynamic">
                                                        <RequiredField IsRequired="True"></RequiredField>
                                                    </ValidationSettings>
                                                </dx:ASPxTextBox>
                                            </dx:LayoutItemNestedControlContainer>
                                        </LayoutItemNestedControlCollection>

                                        <Paddings PaddingTop="20px"></Paddings>
                                    </dx:LayoutItem>
                                    <dx:LayoutItem Caption="Description :" Width="100%" Paddings-PaddingTop="20px">
                                        <LayoutItemNestedControlCollection>
                                            <dx:LayoutItemNestedControlContainer>
<<<<<<< HEAD
                                                <dx:ASPxMemo ID="Description" runat="server" Rows="10" Font-Size="Small">
                                                </dx:ASPxMemo>
=======
                                       <%--         <dx:ASPxMemo ID="Description" runat="server" Rows="8" Font-Size="Small" Enabled="false">
                                                </dx:ASPxMemo>--%>
                                                <dx:ASPxHtmlEditor ID="Description" runat="server"  Width="100%" Font-Size="XX-Small"  Enabled="false" ></dx:ASPxHtmlEditor>
>>>>>>> 1685cb1ead13f68a88db1977af778fbc9c58aff1
                                            </dx:LayoutItemNestedControlContainer>
                                        </LayoutItemNestedControlCollection>

                                        <Paddings PaddingTop="20px"></Paddings>
                                    </dx:LayoutItem>
                                    <dx:LayoutItem Caption="Notes :" Width="100%" Paddings-PaddingTop="20px">
                                        <LayoutItemNestedControlCollection>
                                            <dx:LayoutItemNestedControlContainer>
<<<<<<< HEAD
                                                <dx:ASPxMemo ID="Notes" runat="server" Rows="10" Font-Size="Small">
=======
                                                <dx:ASPxMemo ID="Notes" runat="server" Rows="8"  Font-Size="XX-Small" Enabled="false">
>>>>>>> 1685cb1ead13f68a88db1977af778fbc9c58aff1
                                                </dx:ASPxMemo>
                                            </dx:LayoutItemNestedControlContainer>
                                        </LayoutItemNestedControlCollection>

                                        <Paddings PaddingTop="20px"></Paddings>
                                    </dx:LayoutItem>
                                </Items>
                            </dx:LayoutGroup>
                        </Items>
                    </dx:ASPxFormLayout>

                    <dx:ASPxFormLayout runat="server" ID="ASPxFormLayout1" CssClass="formLayout" Font-Size="Small" Theme="Default">
                        <SettingsAdaptivity AdaptivityMode="SingleColumnWindowLimit" SwitchToSingleColumnAtWindowInnerWidth="700" />
                        <Items>
                            <dx:LayoutGroup Caption="Attachments " ColCount="1" GroupBoxDecoration="HeadingLine" UseDefaultPaddings="false" Paddings-PaddingTop="10">
                                <Paddings PaddingTop="10px"></Paddings>
                                <GroupBoxStyle>
                                    <Caption Font-Bold="true" Font-Size="16" />
                                </GroupBoxStyle>
                                <Items>
                                    <dx:LayoutItem Caption="">
                                        <LayoutItemNestedControlCollection>
                                            <dx:LayoutItemNestedControlContainer>
                                                <div class="row">
                                                    <dx:ASPxLabel ID="ErrorLabel" runat="server" Text="" ForeColor="Red" Font-Size="1pc"></dx:ASPxLabel>
                                                    <dx:ASPxLabel ID="SuccessLabel" runat="server" Text="" ForeColor="green" Font-Size="1pc"></dx:ASPxLabel>
                                                    <asp:FileUpload ID="FileUpload" runat="server" AllowMultiple="true" Theme="Metropolis" />
<<<<<<< HEAD
                                                    <%--    <dx:ASPxButton ID="bUpload" runat="server" Text="Attach" OnClick="bUpload_Click" Theme="Metropolis">
                                                        <Image IconID="mail_attachment_16x16">
                                                        </Image>
                                                    </dx:ASPxButton>--%>
=======
>>>>>>> 1685cb1ead13f68a88db1977af778fbc9c58aff1
                                                </div>
                                            </dx:LayoutItemNestedControlContainer>
                                        </LayoutItemNestedControlCollection>
                                    </dx:LayoutItem>
                                    <dx:LayoutItem Caption="">
                                        <LayoutItemNestedControlCollection>
                                            <dx:LayoutItemNestedControlContainer>
<<<<<<< HEAD
                                                <dx:ASPxGridView ID="GridViewFiles" runat="server" Theme="Metropolis">
=======
                                                <dx:ASPxGridView ID="GridViewFiles" runat="server" Theme="Metropolis"  Font-Size="XX-Small">
>>>>>>> 1685cb1ead13f68a88db1977af778fbc9c58aff1
                                                    <SettingsPopup>
                                                        <FilterControl AutoUpdatePosition="False"></FilterControl>
                                                    </SettingsPopup>
                                                    <Columns>
                                                        <dx:GridViewDataTextColumn FieldName="FileName" Caption="File Name" />
                                                        <dx:GridViewDataTextColumn FieldName="HashFileName" Caption="Hash File Name" />
                                                        <dx:GridViewDataTextColumn FieldName="Extension" Caption="Extension" />
                                                        <dx:GridViewDataTextColumn FieldName="CreatedDate" Caption="Created Date" />
                                                        <dx:GridViewDataHyperLinkColumn Caption="View" FieldName="HashFileName"
                                                            PropertiesHyperLinkEdit-NavigateUrlFormatString="~/Attachments/Ticket/{0}"
                                                            PropertiesHyperLinkEdit-Text="View">
                                                            <PropertiesHyperLinkEdit Text="View" NavigateUrlFormatString="~/Attachments/HelpDesK/Ticket/{0}"></PropertiesHyperLinkEdit>
                                                        </dx:GridViewDataHyperLinkColumn>
                                                    </Columns>
                                                </dx:ASPxGridView>
                                            </dx:LayoutItemNestedControlContainer>
                                        </LayoutItemNestedControlCollection>
                                    </dx:LayoutItem>

                                </Items>
                            </dx:LayoutGroup>
                        </Items>
                    </dx:ASPxFormLayout>
                </dx:ContentControl>
            </ContentCollection>
        </dx:TabPage>
        <%-- Reply--%>

<<<<<<< HEAD
        <dx:TabPage Text="Replying">
=======
        <dx:TabPage Text="Replying" >
>>>>>>> 1685cb1ead13f68a88db1977af778fbc9c58aff1
            <ActiveTabStyle BackColor="Black">
            </ActiveTabStyle>
            <ContentCollection>
                <dx:ContentControl ID="ContentControl3" runat="server">
<<<<<<< HEAD
                    <dx:ASPxFormLayout runat="server" ID="ASPxFormLayout2" CssClass="formLayout" Font-Size="Small" Theme="Default">
=======
                    <dx:ASPxFormLayout runat="server" ID="ASPxFormLayout2" CssClass="formLayout"  Font-Size="XX-Small" Theme="Default">
>>>>>>> 1685cb1ead13f68a88db1977af778fbc9c58aff1
                        <SettingsAdaptivity AdaptivityMode="SingleColumnWindowLimit" SwitchToSingleColumnAtWindowInnerWidth="700" />
                        <Items>
                            <dx:LayoutGroup Caption="Replying" ColCount="1" GroupBoxDecoration="HeadingLine" UseDefaultPaddings="false" Paddings-PaddingTop="10">
                                <Paddings PaddingTop="10px"></Paddings>
                                <GroupBoxStyle>
                                    <Caption Font-Bold="true" Font-Size="16" />
                                </GroupBoxStyle>
                                <Items>
                                    <dx:LayoutItem Caption="">
                                        <LayoutItemNestedControlCollection>
                                            <dx:LayoutItemNestedControlContainer>
<<<<<<< HEAD
                                                <dx:ASPxMemo ID="txtReply" runat="server" Rows="8" Font-Size="Small">
=======
                                                <dx:ASPxMemo ID="txtReply" runat="server" Rows="8"  Font-Size="XX-Small">
>>>>>>> 1685cb1ead13f68a88db1977af778fbc9c58aff1
                                                          <ValidationSettings RequiredField-IsRequired="true" Display="Dynamic">
                                                        <RequiredField IsRequired="True"></RequiredField>
                                                    </ValidationSettings>
                                                </dx:ASPxMemo>
                                            </dx:LayoutItemNestedControlContainer>
                                        </LayoutItemNestedControlCollection>
                                    </dx:LayoutItem>
                                    <dx:LayoutItem Caption="">
                                        <LayoutItemNestedControlCollection>
                                            <dx:LayoutItemNestedControlContainer>
                                                <dx:ASPxButton ID="bReply" runat="server" Text="Send Reply" Width="100" Theme="Metropolis" OnClick="bReply_Click">
                                                    <Image IconID="iconbuilder_actions_send_svg_16x16"></Image>
                                                </dx:ASPxButton>
<<<<<<< HEAD
                                                <asp:FileUpload ID="ReplyFileUpload" runat="server" AllowMultiple="true" Theme="Metropolis" />
=======
                                                <asp:FileUpload ID="ReplyFileUpload" runat="server" AllowMultiple="true" Visible="true" Theme="Metropolis" />
>>>>>>> 1685cb1ead13f68a88db1977af778fbc9c58aff1
                                            </dx:LayoutItemNestedControlContainer>
                                        </LayoutItemNestedControlCollection>
                                    </dx:LayoutItem>

                                </Items>
                            </dx:LayoutGroup>
                        </Items>
                    </dx:ASPxFormLayout>
<<<<<<< HEAD
                    <dx:ASPxFormLayout runat="server" ID="ASPxFormLayout4" CssClass="formLayout" Font-Size="Small" Theme="Default">
=======
                    <dx:ASPxFormLayout runat="server" ID="ASPxFormLayout4" CssClass="formLayout"  Font-Size="XX-Small" Theme="Default">
>>>>>>> 1685cb1ead13f68a88db1977af778fbc9c58aff1
                        <SettingsAdaptivity AdaptivityMode="SingleColumnWindowLimit" SwitchToSingleColumnAtWindowInnerWidth="700" />
                        <Items>
                            <dx:LayoutGroup Caption="Conversations" ColCount="1" GroupBoxDecoration="HeadingLine" UseDefaultPaddings="false" Paddings-PaddingTop="10">
                                <Paddings PaddingTop="10px"></Paddings>
                                <GroupBoxStyle>
                                    <Caption Font-Bold="true" Font-Size="16" />
                                </GroupBoxStyle>
                                <Items>
                                    <dx:LayoutItem Caption="">
                                        <LayoutItemNestedControlCollection>
                                            <dx:LayoutItemNestedControlContainer>
<<<<<<< HEAD
                                                <%--<dx:ASPxCardView ID="CardView" ClientInstanceName="cardView" runat="server" KeyFieldName="Reply_ID" Font-Size="Small" Width="100%">
                                                    <SettingsPopup>
                                                        <FilterControl AutoUpdatePosition="False"></FilterControl>
                                                    </SettingsPopup>
                                                    <SettingsExport ExportSelectedCardsOnly="False"></SettingsExport>
                                                    <Columns>
                                                        <dx:CardViewColumn FieldName="Ticket_ID" />
                                                        <dx:CardViewColumn FieldName="Reply_ID" />
                                                        <dx:CardViewDateColumn FieldName="Reply" />
                                                        <dx:CardViewColumn FieldName="CreatedDate" />
                                                    </Columns>
                                                    <CardLayoutProperties>
                                                        <Items>
                                                            <dx:CardViewColumnLayoutItem ColumnName="Reply_ID" />
                                                            <dx:CardViewColumnLayoutItem ColumnName="Ticket_ID" />
                                                            <dx:CardViewColumnLayoutItem ColumnName="Reply" />
                                                            <dx:CardViewColumnLayoutItem ColumnName="CreatedDate" />
                                                        </Items>
                                                    </CardLayoutProperties>
                                                    <Settings ShowHeaderPanel="true" />
                                                    <SettingsPager EnableAdaptivity="true" />
                                                    <ClientSideEvents Init="cardView_Init" BeginCallback="cardView_BeginCallback" EndCallback="cardView_EndCallback" />
                                                    <StylesExport>
                                                        <Card BorderSize="1" BorderSides="All"></Card>
                                                        <Group BorderSize="1" BorderSides="All"></Group>
                                                        <TabbedGroup BorderSize="1" BorderSides="All"></TabbedGroup>
                                                        <Tab BorderSize="1"></Tab>
                                                    </StylesExport>
                                                </dx:ASPxCardView>--%>



                                                 <dx:ASPxCardView ID="CardView" ClientInstanceName="cardView" runat="server" KeyFieldName="ID" Font-Size="Small" Width="100%" Theme="DevEx">
                                                         <SettingsBehavior AllowSort="True" />


                                                    <Settings ShowHeaderPanel="True" />
                                                    <SettingsPager EnableAdaptivity="true"  />
                                                    <ClientSideEvents Init="cardView_Init" BeginCallback="cardView_BeginCallback" EndCallback="cardView_EndCallback" />
                                                    <StylesExport>
                                                        <Card BorderSize="1" BorderSides="All"></Card>
                                                        <Group BorderSize="1" BorderSides="Top"></Group>
                                                        <TabbedGroup BorderSize="1" BorderSides="All"></TabbedGroup>
                                                        <Tab BorderSize="1"></Tab>
                                                    </StylesExport>
                                                    <ClientSideEvents Init="cardView_Init" BeginCallback="cardView_BeginCallback" EndCallback="cardView_EndCallback" />
                                                    <SettingsPager EnableAdaptivity="true" Visible="False" />
                                                    <SettingsPopup>
                                                        <FilterControl AutoUpdatePosition="False"></FilterControl>
                                                    </SettingsPopup>
                                                    <SettingsExport ExportSelectedCardsOnly="False"></SettingsExport>
                                                    <Columns>
                                                        <dx:CardViewColumn FieldName="Ticket_ID" />
                                                        <dx:CardViewColumn FieldName="Reply_ID" />
                                                        <dx:CardViewColumn FieldName="Reply" />
                                                        <dx:CardViewColumn FieldName="CreatedBy" Caption="Reply By " />
<dx:CardViewColumn FieldName="CreatedDate" Caption="Reply Date" SortOrder="Ascending">
    <DataItemTemplate>
        <dx:ASPxLabel runat="server" Text='<%# Eval("CreatedDate", "{0:dd/MM/yyyy hh:mm:ss tt}") %>' />
    </DataItemTemplate>
</dx:CardViewColumn>


                                                    </Columns>

                                                    <CardLayoutProperties>
                                                        <Items>
                                                            <dx:CardViewCommandLayoutItem ColSpan="1" HorizontalAlign="Right" ShowSelectCheckbox="True">
                                                            </dx:CardViewCommandLayoutItem>
                                                            <dx:CardViewColumnLayoutItem ColumnName="Reply_ID" />
                                                            <dx:CardViewColumnLayoutItem ColumnName="Ticket_ID" />
                                                            <dx:CardViewColumnLayoutItem ColumnName="Reply" />
                                                            <dx:CardViewColumnLayoutItem ColumnName="CreatedBy"  Caption="Reply By" />
                                                      <dx:CardViewColumnLayoutItem ColumnName="CreatedDate" Caption="Reply Date" >
                                                    </dx:CardViewColumnLayoutItem>

                                                               

                                                         </Items>
                                                    </CardLayoutProperties>


                                                    <StylesExport>
                                                        <Card BorderSize="1" BorderSides="All"></Card>
                                                        <Group BorderSize="1" BorderSides="Top"></Group>
                                                        <TabbedGroup BorderSize="1" BorderSides="All"></TabbedGroup>
                                                        <Tab BorderSize="1"></Tab>
                                                    </StylesExport>
                                                </dx:ASPxCardView>
=======
                                      <dx:ASPxCardView ID="CardView" ClientInstanceName="cardView" runat="server" KeyFieldName="ID"  Font-Size="XX-Small" Width="100%" Theme="BlackGlass">
    <SettingsBehavior AllowSort="True" />
    <SettingsPager EnableAdaptivity="true" Visible="True" />
    <SettingsSearchPanel Visible="true" />
    <SettingsPopup>
        <FilterControl AutoUpdatePosition="False" />
    </SettingsPopup>
    <SettingsExport ExportSelectedCardsOnly="False" />
    <Columns>
        <dx:CardViewColumn FieldName="Ticket_ID" />
        <dx:CardViewColumn FieldName="Reply_ID" />
        <dx:CardViewColumn FieldName="CreatedBy" Caption="Reply By " />
        <dx:CardViewColumn FieldName="CreatedDate" Caption="Reply Date" SortOrder="Ascending">
            <DataItemTemplate>
                <dx:ASPxLabel runat="server" Text='<%# Eval("CreatedDate", "{0:dd/MM/yyyy hh:mm:ss tt}") %>' />
            </DataItemTemplate>
        </dx:CardViewColumn>
          <dx:CardViewColumn FieldName="Reply" />
    </Columns>
    <CardLayoutProperties>
        <Items>
             <dx:CardViewCommandLayoutItem ColSpan="1" HorizontalAlign="Right" ShowSelectCheckbox="True" />
            <dx:CardViewColumnLayoutItem ColumnName="Reply_ID" />
            <dx:CardViewColumnLayoutItem ColumnName="Ticket_ID" />
             <dx:CardViewColumnLayoutItem ColumnName="CreatedBy" Caption="Reply By" />
            <dx:CardViewColumnLayoutItem ColumnName="CreatedDate" Caption="Reply Date" />
            <dx:CardViewColumnLayoutItem ColumnName="Reply" />
        </Items>
    </CardLayoutProperties>
</dx:ASPxCardView>
>>>>>>> 1685cb1ead13f68a88db1977af778fbc9c58aff1
                                            </dx:LayoutItemNestedControlContainer>
                                        </LayoutItemNestedControlCollection>
                                    </dx:LayoutItem>

                                </Items>
                            </dx:LayoutGroup>
                        </Items>
                    </dx:ASPxFormLayout>

                </dx:ContentControl>
            </ContentCollection>
        </dx:TabPage>
<<<<<<< HEAD
        <dx:TabPage Text="Log">
            <ActiveTabStyle BackColor="Black">
            </ActiveTabStyle>
            <ContentCollection>
                <dx:ContentControl ID="ContentControl2" runat="server">
                    <dx:ASPxFormLayout runat="server" ID="ASPxFormLayout5" CssClass="formLayout" Font-Size="Small" Theme="Default">
                        <SettingsAdaptivity AdaptivityMode="SingleColumnWindowLimit" SwitchToSingleColumnAtWindowInnerWidth="700" />
                        <Items>
                            <dx:LayoutGroup Caption="Log " ColCount="1" GroupBoxDecoration="HeadingLine" UseDefaultPaddings="false" Paddings-PaddingTop="10">
                                <Paddings PaddingTop="10px"></Paddings>
                                <GroupBoxStyle>
                                    <Caption Font-Bold="true" Font-Size="16" />
                                </GroupBoxStyle>
                                <Items>
                                    <dx:LayoutItem Caption="">
                                        <LayoutItemNestedControlCollection>
                                            <dx:LayoutItemNestedControlContainer>
                                            </dx:LayoutItemNestedControlContainer>
                                        </LayoutItemNestedControlCollection>
                                    </dx:LayoutItem>
                                    <dx:LayoutItem Caption="">
                                        <LayoutItemNestedControlCollection>
                                            <dx:LayoutItemNestedControlContainer>
                                            </dx:LayoutItemNestedControlContainer>
                                        </LayoutItemNestedControlCollection>
                                    </dx:LayoutItem>
                                    <dx:LayoutItem Caption="" Paddings-PaddingTop="30px">
                                        <LayoutItemNestedControlCollection>
                                            <dx:LayoutItemNestedControlContainer>
                                            </dx:LayoutItemNestedControlContainer>
                                        </LayoutItemNestedControlCollection>

                                        <Paddings PaddingTop="30px"></Paddings>
                                    </dx:LayoutItem>
                                </Items>
                            </dx:LayoutGroup>
                        </Items>
                    </dx:ASPxFormLayout>

                </dx:ContentControl>
            </ContentCollection>
        </dx:TabPage>
=======
>>>>>>> 1685cb1ead13f68a88db1977af778fbc9c58aff1
    </TabPages>
</dx:ASPxPageControl>

<dx:ASPxTextBox ID="TicketID" runat="server" Width="170px" Visible="false" ReadOnly="true"></dx:ASPxTextBox>