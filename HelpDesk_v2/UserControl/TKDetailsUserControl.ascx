<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="TKDetailsUserControl.ascx.cs" Inherits="HelpDesk_v1.UserControl.TKDetailsUserControl" %>
<%@ Register Assembly="DevExpress.Web.ASPxHtmlEditor.v21.2, Version=21.2.3.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web.ASPxHtmlEditor" TagPrefix="dx" %>
<%@ Register Assembly="DevExpress.XtraReports.v21.2.Web.WebForms, Version=21.2.3.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.XtraReports.Web" TagPrefix="dx" %>

<script src="../Content/js/sweetalert/JavaScript.js"></script>

<div style="background-color: gainsboro; width: 100%">
    <dx:ASPxButton ID="bUpdateTicket" runat="server" Font-Size="XX-Small" Text="Update" Width="80" Theme="Metropolis" OnClick="bUpdateTicket_Click" >
        <Image IconID="dashboards_updatedataextract_svg_16x16">
        </Image>
    </dx:ASPxButton>

    <dx:ASPxButton ID="bTicketComplete" runat="server" Text="Complete" Font-Size="XX-Small" Width="80" Theme="Metropolis" OnClick="bTicketComplete_Click" CausesValidation="false">
        <Image IconID="outlookinspired_markcomplete_svg_16x16">
        </Image>
    </dx:ASPxButton>

    <dx:ASPxButton ID="bTicketCancel" runat="server" Text="Cancel" Font-Size="XX-Small" Width="80" Theme="Metropolis" OnClick="bTicketCancel_Click" CausesValidation="false">
        <Image IconID="outlookinspired_cancel_svg_16x16">
        </Image>
    </dx:ASPxButton>
            <dx:ASPxButton ID="bTicketApprovalPopup" runat="server" Text="Approval"  Font-Size="XX-Small" Width="80" Theme="Metropolis" OnClick="bTicketApprovalPopup_Click"  >
        <Image IconID="businessobjects_bo_validation_svg_16x16">
        </Image>
    </dx:ASPxButton>
           <dx:ASPxButton ID="PrintTicket" runat="server" Text="Print" Font-Size="XX-Small" Width="80" Theme="Metropolis" OnClick="PrintTicket_Click" CausesValidation="false">
                <Image IconID="print_print_16x16" />
            </dx:ASPxButton>
    </div>
  <hr style="background-color: orangered; color: orangered; height: 3px" />
<br />

  <dx:ASPxPopupControl ID="PopupControl" runat="server" ShowOnPageLoad="false" ClientInstanceName="modal1" HeaderText="Confirmation Message" CloseOnEscape="false" CloseAction="CloseButton" ShowFooter="true" Font-Size="Small">
        <ContentStyle Paddings-Padding="0" Paddings-PaddingTop="12">
            <Paddings Padding="0px" PaddingTop="12px" PaddingLeft="30%" PaddingBottom="12px"></Paddings>
        </ContentStyle>
        <SettingsAdaptivity Mode="Always" VerticalAlign="WindowCenter" MaxWidth="30%" />
        <ContentCollection>
            <dx:PopupControlContentControl>
                      <dx:ASPxLabel ID="txtConfirmationmessage" runat="server" Font-Size="Small" Font-Bold="true"
                        Text="Do you want to approve this ticket ? " Border-BorderStyle="None"></dx:ASPxLabel>
                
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
                                            <dx:ASPxButton ID="bTicketApprovalCancelPopup" runat="server" CssClass="cancelButton" Text="Cancel" AutoPostBack="false" Width="80" Theme="Metropolis" Font-Size="XX-Small"  OnClick="bTicketApprovalCancelPopup_Click">
                                                <ClientSideEvents Click="function(s, e) { modal1.Hide(); }" />
                                                <Image IconID="actions_cancel_16x16"></Image>
                                            </dx:ASPxButton>
                                               <dx:ASPxButton ID="bTicketApproval" runat="server" Text="Approval"  Font-Size="XX-Small" Width="80" Theme="Metropolis" OnClick="bTicketApproval_Click" >
                                                  <Image IconID="businessobjects_bo_validation_svg_16x16">
                                               </Image>
                                           </dx:ASPxButton>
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
  
<dx:ASPxPageControl ID="ASPxPageControl1" runat="server" Width="100%" Height="350px"
    CssClass="dxtcFixed dxtcAligned horizontal-center-aligned" TabAlign="Justify" ActiveTabIndex="0" EnableTabScrolling="True" Theme="Metropolis" >
    <TabStyle Paddings-PaddingLeft="50px" Paddings-PaddingRight="50px">
        <Paddings PaddingLeft="50px" PaddingRight="50px"></Paddings>
    </TabStyle>
    <ContentStyle>
        <Paddings PaddingLeft="20px" />
    </ContentStyle>

    <TabPages>
        <dx:TabPage Text="Ticket Information" >
            <ActiveTabStyle BackColor="Black" >
            </ActiveTabStyle>
            <ContentCollection>
                <dx:ContentControl ID="ContentControl1" runat="server">

                         <dx:ASPxFormLayout runat="server" ID="ASPxFormLayout3" CssClass="formLayout" Font-Size="XX-Small" Theme="Default">
                        <SettingsAdaptivity AdaptivityMode="SingleColumnWindowLimit" SwitchToSingleColumnAtWindowInnerWidth="700" />
                        <Items>
                            <dx:LayoutGroup Caption="Ticket" ColCount="4" GroupBoxDecoration="HeadingLine" UseDefaultPaddings="false" Paddings-PaddingTop="10">
                                <Paddings PaddingTop="0px"></Paddings>
                                <GroupBoxStyle>
                                    <Caption Font-Bold="true" Font-Size="16" />
                                </GroupBoxStyle>
                                <Items>
                                  <dx:LayoutItem Caption="Ticket NO :" >
                                        <LayoutItemNestedControlCollection>
                                            <dx:LayoutItemNestedControlContainer>
                                                <dx:ASPxTextBox runat="server" ID="Ticket_NO" ReadOnly="true" Border-BorderStyle="None" Font-Size="XX-Small">
                                                    <Border BorderStyle="None"></Border>
                                                </dx:ASPxTextBox>
                                            </dx:LayoutItemNestedControlContainer>
                                        </LayoutItemNestedControlCollection>
                                    </dx:LayoutItem>

                                    <dx:LayoutItem Caption="State :" >
                                        <LayoutItemNestedControlCollection>
                                            <dx:LayoutItemNestedControlContainer>
                                                <dx:ASPxComboBox ID="State" runat="server" Font-Size="XX-Small">
                                                    <ValidationSettings RequiredField-IsRequired="true" Display="Dynamic">
                                                        <RequiredField IsRequired="True"></RequiredField>
                                                    </ValidationSettings>
                                                </dx:ASPxComboBox>
                                            </dx:LayoutItemNestedControlContainer>
                                        </LayoutItemNestedControlCollection>
                                    </dx:LayoutItem>

                                    <dx:LayoutItem Caption="Created By :" >
                                        <LayoutItemNestedControlCollection>
                                            <dx:LayoutItemNestedControlContainer>
                                                <dx:ASPxTextBox runat="server" ID="CreatedBy" ReadOnly="true" Border-BorderStyle="None" Font-Size="XX-Small">
                                                 <Border BorderStyle="None"></Border>
                                                </dx:ASPxTextBox>
                                            </dx:LayoutItemNestedControlContainer>
                                        </LayoutItemNestedControlCollection>
                                        </dx:LayoutItem>

                                    <dx:LayoutItem Caption="Created On :"  >
                                           <LayoutItemNestedControlCollection>
                                           <dx:LayoutItemNestedControlContainer>
                                           <dx:ASPxTextBox runat="server" ID="CreatedOn" ReadOnly="true" Border-BorderStyle="None" Font-Size="XX-Small" >
                                           <Border BorderStyle="None"></Border>
                                           </dx:ASPxTextBox>
                                           </dx:LayoutItemNestedControlContainer>
                                           </LayoutItemNestedControlCollection>
                                           </dx:LayoutItem>



                               <dx:LayoutItem Caption="Modify By :" >
                    <LayoutItemNestedControlCollection>
                        <dx:LayoutItemNestedControlContainer>
                            <dx:ASPxTextBox runat="server" ID="ModifyBy" ReadOnly="true" Border-BorderStyle="None" Font-Size="XX-Small">
                                <Border BorderStyle="None"></Border>
                            </dx:ASPxTextBox>
                        </dx:LayoutItemNestedControlContainer>
                    </LayoutItemNestedControlCollection>
                    <Paddings PaddingTop="20px"></Paddings>
                </dx:LayoutItem>


                <dx:LayoutItem Caption="Modify On :"  >
                    <LayoutItemNestedControlCollection>
                        <dx:LayoutItemNestedControlContainer>
                            <dx:ASPxTextBox runat="server" ID="ModifyOn" ReadOnly="true" Border-BorderStyle="None" Font-Size="XX-Small">
                                <Border BorderStyle="None"></Border>
                            </dx:ASPxTextBox>
                        </dx:LayoutItemNestedControlContainer>
                    </LayoutItemNestedControlCollection>
                    <Paddings PaddingTop="20px"></Paddings>
                </dx:LayoutItem>    
                                    
                                    
                    <dx:LayoutItem Caption="Approved by :"  >
                    <LayoutItemNestedControlCollection>
                        <dx:LayoutItemNestedControlContainer>
                            <dx:ASPxTextBox runat="server" ID="Approvedby" ReadOnly="true" Border-BorderStyle="None" Font-Size="XX-Small">
                                <Border BorderStyle="None"></Border>
                            </dx:ASPxTextBox>
                        </dx:LayoutItemNestedControlContainer>
                    </LayoutItemNestedControlCollection>
                    <Paddings PaddingTop="20px"></Paddings>
                </dx:LayoutItem>  
                                    
                                    
                 <dx:LayoutItem Caption="Approved On :"  >
                    <LayoutItemNestedControlCollection>
                        <dx:LayoutItemNestedControlContainer>
                            <dx:ASPxTextBox runat="server" ID="ApprovedOn" ReadOnly="true" Border-BorderStyle="None" Font-Size="XX-Small">
                                <Border BorderStyle="None"></Border>
                            </dx:ASPxTextBox>
                        </dx:LayoutItemNestedControlContainer>
                    </LayoutItemNestedControlCollection>
                    <Paddings PaddingTop="20px"></Paddings>
                </dx:LayoutItem>
        
                                </Items>
                            </dx:LayoutGroup>
                        </Items>
                    </dx:ASPxFormLayout>

                    <dx:ASPxFormLayout runat="server" ID="formLayout" CssClass="formLayout" Font-Size="XX-Small" Theme="Default">
                        <SettingsAdaptivity AdaptivityMode="SingleColumnWindowLimit" SwitchToSingleColumnAtWindowInnerWidth="700" />
                        <Items>
                            <dx:LayoutGroup Caption="" ColCount="3" GroupBoxDecoration="None" UseDefaultPaddings="false" Paddings-PaddingTop="10">
                                <Paddings PaddingTop="0px"></Paddings>
                                <GroupBoxStyle>
                                    <Caption Font-Bold="true" Font-Size="16" />
                                </GroupBoxStyle>
                                <Items>

                                                <dx:LayoutItem Caption="Requested By :" Paddings-PaddingTop="20px">
                    <LayoutItemNestedControlCollection>
                        <dx:LayoutItemNestedControlContainer>
                            <dx:ASPxComboBox ID="Requestedby" runat="server"  Font-Size="XX-Small">
                                <ValidationSettings RequiredField-IsRequired="true" Display="Dynamic">
                                    <RequiredField IsRequired="True"></RequiredField>
                                </ValidationSettings>
                            </dx:ASPxComboBox>

                        </dx:LayoutItemNestedControlContainer>
                    </LayoutItemNestedControlCollection>

                    <Paddings PaddingTop="20px"></Paddings>
                </dx:LayoutItem>

                                    <dx:LayoutItem Caption="Business Unit :" Paddings-PaddingTop="20px">
                                        <LayoutItemNestedControlCollection>
                                            <dx:LayoutItemNestedControlContainer>
                                                <dx:ASPxComboBox ID="BusinessUnit" runat="server"  Font-Size="XX-Small">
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
                                                <dx:ASPxComboBox ID="Department" runat="server"  Font-Size="XX-Small">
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
                                                <dx:ASPxComboBox ID="ToDepartment" runat="server" Font-Size="XX-Small">
                                                    <ValidationSettings RequiredField-IsRequired="true" Display="Dynamic">
                                                        <RequiredField IsRequired="True"></RequiredField>
                                                    </ValidationSettings>
                                                </dx:ASPxComboBox>
                                            </dx:LayoutItemNestedControlContainer>
                                        </LayoutItemNestedControlCollection>

                                        <Paddings PaddingTop="20px"></Paddings>
                                    </dx:LayoutItem>
                                    <dx:LayoutItem Caption="Priority :" Paddings-PaddingTop="20px">
                                        <LayoutItemNestedControlCollection>
                                            <dx:LayoutItemNestedControlContainer>
                                                <dx:ASPxComboBox ID="Priority" runat="server" Font-Size="XX-Small">
                                                    <ValidationSettings RequiredField-IsRequired="true" Display="Dynamic">
                                                        <RequiredField IsRequired="True"></RequiredField>
                                                    </ValidationSettings>
                                                </dx:ASPxComboBox>
                                            </dx:LayoutItemNestedControlContainer>
                                        </LayoutItemNestedControlCollection>

                                        <Paddings PaddingTop="20px"></Paddings>
                                    </dx:LayoutItem>
                                    <dx:LayoutItem Caption="Category :" Paddings-PaddingTop="20px">
    <LayoutItemNestedControlCollection>
        <dx:LayoutItemNestedControlContainer>
            <dx:ASPxComboBox ID="ddlCategory" 
                             runat="server" 
                            Font-Size="XX-Small"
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
            <dx:ASPxComboBox ID="ddlSubCategory" runat="server" Font-Size="XX-Small">
       <%--         <ValidationSettings RequiredField-IsRequired="true" Display="Dynamic">
                    <RequiredField IsRequired="True"></RequiredField>
                </ValidationSettings>--%>
            </dx:ASPxComboBox>
        </dx:LayoutItemNestedControlContainer>
    </LayoutItemNestedControlCollection>
    <Paddings PaddingTop="20px"></Paddings>
</dx:LayoutItem>
                                    <dx:LayoutItem Caption="Start Date :" Paddings-PaddingTop="20px">
                                        <LayoutItemNestedControlCollection>
                                            <dx:LayoutItemNestedControlContainer>
                                                <dx:ASPxDateEdit runat="server" ID="StartDate" DateOnError="Null" Font-Size="XX-Small" EditFormat="Custom" EditFormatString="dd/MM/yyyy hh:mm:ss tt">
                                                    <TimeSectionProperties Visible="True" />
                                                </dx:ASPxDateEdit>
                                            </dx:LayoutItemNestedControlContainer>
                                        </LayoutItemNestedControlCollection>

                                        <Paddings PaddingTop="20px"></Paddings>
                                    </dx:LayoutItem>

                                    <dx:LayoutItem Caption="Due Date :" Paddings-PaddingTop="20px">
                                        <LayoutItemNestedControlCollection>
                                            <dx:LayoutItemNestedControlContainer>
                                                <dx:ASPxDateEdit runat="server" ID="DueDate" DateOnError="Null" Font-Size="XX-Small" EditFormat="Custom" EditFormatString="dd/MM/yyyy hh:mm:ss tt">
                                                    <TimeSectionProperties Visible="True" />
                                                </dx:ASPxDateEdit>
                                            </dx:LayoutItemNestedControlContainer>
                                        </LayoutItemNestedControlCollection>

                                        <Paddings PaddingTop="20px"></Paddings>
                                    </dx:LayoutItem>
                                    <dx:LayoutItem Caption="Took Time" Paddings-PaddingTop="20px">
                                        <LayoutItemNestedControlCollection>
                                            <dx:LayoutItemNestedControlContainer>
                                                <dx:ASPxLabel ID="Days" runat="server" Font-Size="XX-Small"></dx:ASPxLabel>
                                                <dx:ASPxLabel ID="Hours" runat="server" Font-Size="XX-Small"></dx:ASPxLabel>
                                                <dx:ASPxLabel ID="Minutes" runat="server" Font-Size="XX-Small"></dx:ASPxLabel>
                                                <dx:ASPxLabel ID="Seconds" runat="server" Font-Size="XX-Small"></dx:ASPxLabel>
                                            </dx:LayoutItemNestedControlContainer>
                                        </LayoutItemNestedControlCollection>

                                        <Paddings PaddingTop="20px"></Paddings>
                                    </dx:LayoutItem>

                                         <dx:LayoutItem Caption="Assign :"  Paddings-PaddingTop="20px">
                                        <LayoutItemNestedControlCollection>
                                            <dx:LayoutItemNestedControlContainer>
                                       <dx:ASPxComboBox ID="AssignComboBox" runat="server" EnableMultiSelect="False" DropDownStyle="DropDown" Font-Size="XX-Small">
                                        </dx:ASPxComboBox>

                                                    <dx:ASPxButton ID="AssignButton" runat="server" Text="Assign" Width="100" Theme="Metropolis" OnClick="AssignButton_Click" CausesValidation="false">
                                                     <Image IconID="people_assignto_16x16">
                                                      </Image>
                                                     </dx:ASPxButton>
                                                   <dx:ASPxLabel ID="AssignchecK" runat="server" Text="" Font-Size="1pc"></dx:ASPxLabel>

                                            </dx:LayoutItemNestedControlContainer>
                                        </LayoutItemNestedControlCollection>

                                        <Paddings PaddingTop="20px"></Paddings>
                                    </dx:LayoutItem>

                                          <dx:LayoutItem Caption="AssignTo :"  Paddings-PaddingTop="20px">
                                        <LayoutItemNestedControlCollection>
                                            <dx:LayoutItemNestedControlContainer>
                                              <dx:ASPxListBox ID="AssignToListBox" runat="server"  Height="60px" EnableScrolling="True" Font-Size="XX-Small"></dx:ASPxListBox>
                                            </dx:LayoutItemNestedControlContainer>
                                        </LayoutItemNestedControlCollection>

                                        <Paddings PaddingTop="20px"></Paddings>
                                    </dx:LayoutItem>
                                    <dx:LayoutItem Caption="Subject :" Width="100%" Paddings-PaddingTop="20px">
                                        <LayoutItemNestedControlCollection>
                                            <dx:LayoutItemNestedControlContainer>
                                                <dx:ASPxTextBox runat="server" ID="Subject" Font-Size="XX-Small">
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
                                             <%--   <dx:ASPxMemo ID="Description" runat="server" Rows="10" Font-Size="Small">
                                                </dx:ASPxMemo>--%>
                                                <dx:ASPxHtmlEditor ID="Description" runat="server" Font-Size="XX-Small"  Width="100%" ></dx:ASPxHtmlEditor>
                                                
                                                <asp:TextBox ID="DescriptionTextOutput" Font-Size="XX-Small" runat="server" TextMode="MultiLine" Width="100%" Height="300px" Visible="false" ReadOnly="true"></asp:TextBox>
                                            <%--<asp:Button ID="ButtonConvert" runat="server" Text="Convert to Text" OnClick="ButtonConvert_Click" />--%>
                                            </dx:LayoutItemNestedControlContainer>
                                        </LayoutItemNestedControlCollection>

                                        <Paddings PaddingTop="20px"></Paddings>
                                    </dx:LayoutItem>
                                    <dx:LayoutItem Caption="Notes :" Width="100%" Paddings-PaddingTop="20px">
                                        <LayoutItemNestedControlCollection>
                                            <dx:LayoutItemNestedControlContainer>
                                                <dx:ASPxMemo ID="Notes" runat="server" Rows="10" Font-Size="XX-Small">
                                                </dx:ASPxMemo>
                                            </dx:LayoutItemNestedControlContainer>
                                        </LayoutItemNestedControlCollection>

                                        <Paddings PaddingTop="20px"></Paddings>
                                    </dx:LayoutItem>
                                </Items>
                            </dx:LayoutGroup>
                        </Items>
                    </dx:ASPxFormLayout>

                    <dx:ASPxFormLayout runat="server" ID="ASPxFormLayout1" CssClass="formLayout" Font-Size="XX-Small" Theme="Default">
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
                                                    <%--    <dx:ASPxButton ID="bUpload" runat="server" Text="Attach" OnClick="bUpload_Click" Theme="Metropolis">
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
                              <dx:ASPxGridView ID="GridViewFiles" runat="server" Theme="Metropolis"  Font-Size="XX-Small">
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
        <dx:TabPage Text="Replying" >
            <ActiveTabStyle BackColor="Black">
            </ActiveTabStyle>
            <ContentCollection>
                <dx:ContentControl ID="ContentControl3" runat="server">
                    <dx:ASPxFormLayout runat="server" ID="ASPxFormLayout2" CssClass="formLayout" Font-Size="XX-Small" Theme="Default">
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
                                                <dx:ASPxMemo ID="txtReply" runat="server" Rows="8" Font-Size="XX-Small">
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
                                                <asp:FileUpload ID="ReplyFileUpload" runat="server" AllowMultiple="true" Theme="Metropolis" />
                                            </dx:LayoutItemNestedControlContainer>
                                        </LayoutItemNestedControlCollection>
                                    </dx:LayoutItem>

                                </Items>
                            </dx:LayoutGroup>
                        </Items>
                    </dx:ASPxFormLayout>
                    <dx:ASPxFormLayout runat="server" ID="ASPxFormLayout4" CssClass="formLayout" Font-Size="Small" Theme="Default">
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

  <dx:ASPxCardView ID="CardView" ClientInstanceName="cardView" runat="server" KeyFieldName="ID" Font-Size="XX-Small" Width="100%" Theme="BlackGlass">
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
    </TabPages>
</dx:ASPxPageControl>


   


<dx:ASPxTextBox ID="TicketID" runat="server" Width="170px" Visible="false" ReadOnly="true" Theme="Office365"></dx:ASPxTextBox>