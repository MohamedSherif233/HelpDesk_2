<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="NewTicketUserControl.ascx.cs" Inherits="HelpDesk_v1.UserControl.NewTicketUserControl" %>
<<<<<<< HEAD


<script src="https://cdn.jsdelivr.net/npm/sweetalert2@10"></script>
<script src="https://cdn.jsdelivr.net/npm/sweetalert2@12"></script>

<div style="background-color: gainsboro; width: 100%">

      <dx:ASPxButton ID="bSave" runat="server" Text="Save" Width="100" Theme="Metropolis" OnClick="bSave_Click" >
=======
<%@ Register Assembly="DevExpress.Web.ASPxHtmlEditor.v21.2, Version=21.2.3.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web.ASPxHtmlEditor" TagPrefix="dx" %>

<script src="../Content/js/sweetalert/JavaScript.js"></script>

<div style="background-color: gainsboro; width: 100%">

      <dx:ASPxButton ID="bSave" runat="server" Text="Save" Font-Size="XX-Small"  Width="80" Theme="Metropolis" OnClick="bSave_Click" >
>>>>>>> 1685cb1ead13f68a88db1977af778fbc9c58aff1
       <Image IconID="save_saveall_16x16">
        </Image>
    </dx:ASPxButton>
 
<<<<<<< HEAD
    <dx:ASPxButton ID="bNew" runat="server" Text="New Ticket" Width="100" Theme="Metropolis" OnClick="bNew_Click">
        <Image IconID="tasks_newtask_16x16">
        </Image>
    </dx:ASPxButton>
</div>
<hr style="background-color: orangered; color: orangered; height: 3px" />
<br />
<dx:ASPxFormLayout runat="server" ID="formLayout" CssClass="formLayout" Font-Size="Small" Theme="Default"  >

    <SettingsAdaptivity AdaptivityMode="SingleColumnWindowLimit" SwitchToSingleColumnAtWindowInnerWidth="700" />
    <Items>
        <dx:LayoutGroup Caption="New Ticket" ColCount="3" GroupBoxDecoration="HeadingLine" UseDefaultPaddings="false" Paddings-PaddingTop="10">
            <Paddings PaddingTop="10px"></Paddings>
            <GroupBoxStyle>
                <Caption Font-Bold="true" Font-Size="16" />
=======
    <dx:ASPxButton ID="bNew" runat="server" Text="New Ticket" Font-Size="XX-Small" Width="80" Theme="Metropolis" OnClick="bNew_Click">
        <Image IconID="tasks_newtask_16x16">
        </Image>
    </dx:ASPxButton>
       <dx:ASPxButton ID="PrintTicket" runat="server" Text="Print" Font-Size="XX-Small" Width="80" Theme="Metropolis" OnClick="PrintTicket_Click" CausesValidation="false">
                <Image IconID="print_print_16x16" />
            </dx:ASPxButton>
</div>
<hr style="background-color: orangered; color: orangered; height: 3px" />
<dx:ASPxFormLayout runat="server" ID="formLayout" CssClass="formLayout" Font-Size="XX-Small" Theme="Office365"  >

    <SettingsAdaptivity AdaptivityMode="SingleColumnWindowLimit" SwitchToSingleColumnAtWindowInnerWidth="700" />
    <Items>
        <dx:LayoutGroup Caption="New Ticket" ColCount="4" GroupBoxDecoration="HeadingLine" UseDefaultPaddings="false" Paddings-PaddingTop="0">
            <Paddings PaddingTop="0px"></Paddings>
            <GroupBoxStyle>
                <Caption Font-Bold="true" Font-Size="Small" />
>>>>>>> 1685cb1ead13f68a88db1977af778fbc9c58aff1
            </GroupBoxStyle>
            <Items>
                <dx:LayoutItem Caption="Ticket NO :" >
                    <LayoutItemNestedControlCollection>
                        <dx:LayoutItemNestedControlContainer>
<<<<<<< HEAD
                            <dx:ASPxTextBox runat="server" ID="Ticket_NO" ReadOnly="true" Border-BorderStyle="None" Font-Size="Small">
=======
                            <dx:ASPxTextBox runat="server" ID="Ticket_NO" ReadOnly="true" Border-BorderStyle="None" Font-Size="Small" >
>>>>>>> 1685cb1ead13f68a88db1977af778fbc9c58aff1
                                <Border BorderStyle="None"></Border>
                            </dx:ASPxTextBox>
                        </dx:LayoutItemNestedControlContainer>
                    </LayoutItemNestedControlCollection>
<<<<<<< HEAD

                    <Paddings PaddingTop="20px"></Paddings>
=======
                 
>>>>>>> 1685cb1ead13f68a88db1977af778fbc9c58aff1
                </dx:LayoutItem>
                <dx:LayoutItem Caption="State :" >
                    <LayoutItemNestedControlCollection>
                        <dx:LayoutItemNestedControlContainer>
                            <dx:ASPxTextBox runat="server" ID="State" ReadOnly="true" Border-BorderStyle="None" Font-Size="Small">
                                <Border BorderStyle="None"></Border>
                            </dx:ASPxTextBox>
                        </dx:LayoutItemNestedControlContainer>
                    </LayoutItemNestedControlCollection>
<<<<<<< HEAD
                    <Paddings PaddingTop="20px"></Paddings>
=======
           
>>>>>>> 1685cb1ead13f68a88db1977af778fbc9c58aff1
                </dx:LayoutItem>
                <dx:LayoutItem Caption="Created By :" >
                    <LayoutItemNestedControlCollection>
                        <dx:LayoutItemNestedControlContainer>
                            <dx:ASPxTextBox runat="server" ID="CreatedBy" ReadOnly="true" Border-BorderStyle="None" Font-Size="Small">
                                <Border BorderStyle="None"></Border>
                            </dx:ASPxTextBox>
                        </dx:LayoutItemNestedControlContainer>
                    </LayoutItemNestedControlCollection>
<<<<<<< HEAD
                    <Paddings PaddingTop="20px"></Paddings>
                </dx:LayoutItem>


                <dx:LayoutItem Caption="Created Date :"  >
                    <LayoutItemNestedControlCollection>
                        <dx:LayoutItemNestedControlContainer>
                            <dx:ASPxTextBox runat="server" ID="CreatedDate" ReadOnly="true" Border-BorderStyle="None" Font-Size="Small">
=======
              
                </dx:LayoutItem>
                <dx:LayoutItem Caption="Created On :"  >
                    <LayoutItemNestedControlCollection>
                        <dx:LayoutItemNestedControlContainer>
                            <dx:ASPxTextBox runat="server" ID="CreatedOn" ReadOnly="true" Border-BorderStyle="None" Font-Size="Small">
>>>>>>> 1685cb1ead13f68a88db1977af778fbc9c58aff1
                                <Border BorderStyle="None"></Border>
                            </dx:ASPxTextBox>
                        </dx:LayoutItemNestedControlContainer>
                    </LayoutItemNestedControlCollection>
<<<<<<< HEAD
                    <Paddings PaddingTop="20px"></Paddings>
                </dx:LayoutItem>



                               <dx:LayoutItem Caption="Modify By :" >
                    <LayoutItemNestedControlCollection>
                        <dx:LayoutItemNestedControlContainer>
                            <dx:ASPxTextBox runat="server" ID="ModifyBy" ReadOnly="true" Border-BorderStyle="None" Font-Size="Small">
                                <Border BorderStyle="None"></Border>
                            </dx:ASPxTextBox>
                        </dx:LayoutItemNestedControlContainer>
                    </LayoutItemNestedControlCollection>
                    <Paddings PaddingTop="20px"></Paddings>
                </dx:LayoutItem>


                <dx:LayoutItem Caption="Modify Date :"  >
                    <LayoutItemNestedControlCollection>
                        <dx:LayoutItemNestedControlContainer>
                            <dx:ASPxTextBox runat="server" ID="ModifyDate" ReadOnly="true" Border-BorderStyle="None" Font-Size="Small">
                                <Border BorderStyle="None"></Border>
                            </dx:ASPxTextBox>
                        </dx:LayoutItemNestedControlContainer>
                    </LayoutItemNestedControlCollection>
                    <Paddings PaddingTop="20px"></Paddings>
                </dx:LayoutItem>


            
=======
                
                </dx:LayoutItem>
>>>>>>> 1685cb1ead13f68a88db1977af778fbc9c58aff1
            </Items>
        </dx:LayoutGroup>
    </Items>
</dx:ASPxFormLayout>


<<<<<<< HEAD
<dx:ASPxFormLayout runat="server" ID="ASPxFormLayout1" CssClass="formLayout" Font-Size="Small" Theme="Default" Border-BorderStyle="Outset"  >

    <SettingsAdaptivity AdaptivityMode="SingleColumnWindowLimit" SwitchToSingleColumnAtWindowInnerWidth="700" />
    <Items>
        <dx:LayoutGroup Caption="" ColCount="2" GroupBoxDecoration="HeadingLine" UseDefaultPaddings="false" Paddings-PaddingTop="10">
            <Paddings PaddingTop="10px"></Paddings>
            <GroupBoxStyle>
                <Caption Font-Bold="true" Font-Size="16" />
            </GroupBoxStyle>
            <Items>
            <dx:LayoutItem Caption="Business Unit :" Paddings-PaddingTop="20px">
                    <LayoutItemNestedControlCollection>
                        <dx:LayoutItemNestedControlContainer>
                            <dx:ASPxComboBox ID="BusinessUnit" runat="server" ValueType="System.Guid" Font-Size="Small">
=======
<dx:ASPxFormLayout runat="server" ID="ASPxFormLayout1" CssClass="formLayout" Font-Size="X-Small" Theme="Office365"   >

    <SettingsAdaptivity AdaptivityMode="SingleColumnWindowLimit" SwitchToSingleColumnAtWindowInnerWidth="700" />
    <Items>
        <dx:LayoutGroup Caption="" ColCount="2" GroupBoxDecoration="None" UseDefaultPaddings="false" Paddings-PaddingTop="0">
            <Paddings PaddingTop="0px"></Paddings>
            <GroupBoxStyle>
                <Caption Font-Bold="true" Font-Size="Small" />
            </GroupBoxStyle>
            <Items>
            <dx:LayoutItem Caption="Requested By :" Paddings-PaddingTop="0px">
                    <LayoutItemNestedControlCollection>
                        <dx:LayoutItemNestedControlContainer>
                            <dx:ASPxComboBox ID="Requestedby" runat="server"  Font-Size="X-Small">
>>>>>>> 1685cb1ead13f68a88db1977af778fbc9c58aff1
                                <ValidationSettings RequiredField-IsRequired="true" Display="Dynamic">
                                    <RequiredField IsRequired="True"></RequiredField>
                                </ValidationSettings>
                            </dx:ASPxComboBox>

                        </dx:LayoutItemNestedControlContainer>
                    </LayoutItemNestedControlCollection>

<<<<<<< HEAD
                    <Paddings PaddingTop="20px"></Paddings>
=======
              
                </dx:LayoutItem>
            <dx:LayoutItem Caption="Business Unit :" Paddings-PaddingTop="0px">
                    <LayoutItemNestedControlCollection>
                        <dx:LayoutItemNestedControlContainer>
                            <dx:ASPxComboBox ID="BusinessUnit" runat="server"  Font-Size="X-Small">
                                <ValidationSettings RequiredField-IsRequired="true" Display="Dynamic">
                                    <RequiredField IsRequired="True"></RequiredField>
                                </ValidationSettings>
                            </dx:ASPxComboBox>

                        </dx:LayoutItemNestedControlContainer>
                    </LayoutItemNestedControlCollection>

                
>>>>>>> 1685cb1ead13f68a88db1977af778fbc9c58aff1
                </dx:LayoutItem>
                <dx:LayoutItem Caption="Department :" Paddings-PaddingTop="20px">
                    <LayoutItemNestedControlCollection>
                        <dx:LayoutItemNestedControlContainer>
<<<<<<< HEAD
                            <dx:ASPxComboBox ID="Department" runat="server" ValueType="System.Guid" Font-Size="Small">
=======
                            <dx:ASPxComboBox ID="Department" runat="server"  Font-Size="X-Small">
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
                            <dx:ASPxComboBox ID="ToDepartment" runat="server"  Font-Size="X-Small">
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
                            <dx:ASPxComboBox ID="Priority" runat="server" Font-Size="X-Small">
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
=======
<dx:LayoutItem Caption="Category :" Paddings-PaddingTop="20px" >
    <LayoutItemNestedControlCollection>
        <dx:LayoutItemNestedControlContainer>
            <dx:ASPxComboBox ID="ddlCategory" 
                             runat="server" 
                           Font-Size="X-Small"
                             AutoPostBack="true" 
                             OnSelectedIndexChanged="ddlCategory_SelectedIndexChanged">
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
            <dx:ASPxComboBox ID="ddlSubCategory" runat="server" Font-Size="X-Small">
               <%-- <ValidationSettings RequiredField-IsRequired="true" Display="Dynamic">
                    <RequiredField IsRequired="True"></RequiredField>
                </ValidationSettings>--%>
            </dx:ASPxComboBox>
        </dx:LayoutItemNestedControlContainer>
    </LayoutItemNestedControlCollection>
    <Paddings PaddingTop="20px"></Paddings>
</dx:LayoutItem>
               
>>>>>>> 1685cb1ead13f68a88db1977af778fbc9c58aff1

                <dx:LayoutItem Caption="Subject :" Width="100%" Paddings-PaddingTop="20px">
                    <LayoutItemNestedControlCollection>
                        <dx:LayoutItemNestedControlContainer>
<<<<<<< HEAD
                            <dx:ASPxTextBox runat="server" ID="Subject" Height="2pc">
=======
                            <dx:ASPxTextBox runat="server" ID="Subject"  Height="2pc" Font-Size="X-Small">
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
                            <dx:ASPxMemo ID="Description" runat="server" Rows="10">
                            </dx:ASPxMemo>
=======
                        <%--    <dx:ASPxMemo ID="Description" runat="server" Rows="10" Font-Size="Medium">
                            </dx:ASPxMemo>--%>

                       <dx:ASPxHtmlEditor ID="Description" runat="server"  Width="100%" Font-Size="XX-Small"  >
                                <Settings AllowDesignView="true" AllowHtmlView="False">
                </Settings>
                <SettingsHtmlEditing>
                    <PasteFiltering Attributes="class" />
                </SettingsHtmlEditing>
                       </dx:ASPxHtmlEditor>

>>>>>>> 1685cb1ead13f68a88db1977af778fbc9c58aff1
                        </dx:LayoutItemNestedControlContainer>
                    </LayoutItemNestedControlCollection>

                    <Paddings PaddingTop="20px"></Paddings>
                </dx:LayoutItem>
          
<<<<<<< HEAD
                <dx:LayoutItem Caption="Notes :" Width="100%" Paddings-PaddingTop="20px">
                    <LayoutItemNestedControlCollection>
                        <dx:LayoutItemNestedControlContainer>
                            <dx:ASPxMemo ID="Notes" runat="server" Rows="10">
=======
                <dx:LayoutItem Caption="Notes :" Width="100%" Paddings-PaddingTop="20px" >
                    <LayoutItemNestedControlCollection>
                        <dx:LayoutItemNestedControlContainer>
                            <dx:ASPxMemo ID="Notes" runat="server" Rows="10" Font-Size="X-Small">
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

<dx:ASPxTextBox ID="TicketID" runat="server" Width="170px" ReadOnly="true" Visible="false"></dx:ASPxTextBox>

<br />
<br />

<<<<<<< HEAD
<dx:ASPxFormLayout runat="server" ID="FormLayout1" CssClass="formLayout" Font-Size="Small" Theme="Default">
    <SettingsAdaptivity AdaptivityMode="SingleColumnWindowLimit" SwitchToSingleColumnAtWindowInnerWidth="700" />
    <Items>
        <dx:LayoutGroup Caption="Attachments " ColCount="1" GroupBoxDecoration="HeadingLine" UseDefaultPaddings="false" Paddings-PaddingTop="10">
            <Paddings PaddingTop="10px"></Paddings>
            <GroupBoxStyle>
                <Caption Font-Bold="true" Font-Size="16" />
=======
<dx:ASPxFormLayout runat="server" ID="FormLayout1" CssClass="formLayout" Font-Size="XX-Small" Theme="Office365" >
    <SettingsAdaptivity AdaptivityMode="SingleColumnWindowLimit" SwitchToSingleColumnAtWindowInnerWidth="700" />
    <Items>
        <dx:LayoutGroup Caption="Attachments " ColCount="1" GroupBoxDecoration="HeadingLine" UseDefaultPaddings="false" Paddings-PaddingTop="0">
            <Paddings PaddingTop="0px"></Paddings>
            <GroupBoxStyle>
                <Caption Font-Bold="true" Font-Size="Small" />
>>>>>>> 1685cb1ead13f68a88db1977af778fbc9c58aff1
            </GroupBoxStyle>
            <Items>
                <dx:LayoutItem Caption="">
                    <LayoutItemNestedControlCollection>
                        <dx:LayoutItemNestedControlContainer>
                            <div class="row">
                                <dx:ASPxLabel ID="ErrorLabel" runat="server" Text="" ForeColor="Red" Font-Size="1pc"></dx:ASPxLabel>
                                <dx:ASPxLabel ID="SuccessLabel" runat="server" Text="" ForeColor="green" Font-Size="1pc"></dx:ASPxLabel>
                                <asp:FileUpload ID="FileUpload" runat="server" AllowMultiple="true" Theme="Metropolis" />
                        <%--        <dx:ASPxButton ID="bUpload" runat="server" Text="Attach" OnClick="bUpload_Click" Theme="Metropolis">
                                    <Image IconID="mail_attachment_16x16">
                                    </Image>
                                </dx:ASPxButton>--%>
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
                            <dx:ASPxGridView ID="GridViewFiles" runat="server" Theme="Metropolis" Font-Size="XX-Small">
>>>>>>> 1685cb1ead13f68a88db1977af778fbc9c58aff1
                                <Columns>
                                    <dx:GridViewDataTextColumn FieldName="FileName" Caption="File Name" />
                                    <dx:GridViewDataTextColumn FieldName="HashFileName" Caption="Hash File Name" />
                                    <dx:GridViewDataTextColumn FieldName="Extension" Caption="Extension" />
                                    <dx:GridViewDataTextColumn FieldName="CreatedDate" Caption="Created Date" />
                                    <dx:GridViewDataHyperLinkColumn Caption="View" FieldName="HashFileName"
                                        PropertiesHyperLinkEdit-NavigateUrlFormatString="~/Attachments/HelpDesk/Ticket/{0}"
                                        PropertiesHyperLinkEdit-Text="View" />
                                </Columns>
                            </dx:ASPxGridView>
                        </dx:LayoutItemNestedControlContainer>
                    </LayoutItemNestedControlCollection>
                </dx:LayoutItem>

            </Items>
        </dx:LayoutGroup>
    </Items>
</dx:ASPxFormLayout>

