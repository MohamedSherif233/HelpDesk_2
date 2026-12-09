<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="TKDetailsUC.ascx.cs" Inherits="HelpDesk_v1.UserControl.TKDetailsUC" %>
<%@ Register Assembly="DevExpress.Web.ASPxHtmlEditor.v21.1, Version=21.1.3.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web.ASPxHtmlEditor" TagPrefix="dx" %>
<%@ Register Assembly="DevExpress.XtraReports.v21.1.Web.WebForms, Version=21.1.3.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.XtraReports.Web" TagPrefix="dx" %>

<%@ Register Assembly="DevExpress.Web.ASPxSpellChecker.v21.1, Version=21.1.3.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web.ASPxSpellChecker" TagPrefix="dx" %>

<script src="../Content/js/sweetalert/JavaScript.js"></script>
<script>
    function onRowDblClick(s, e) {
        const grid = s;
        const rowIndex = e.visibleIndex;
        const uploadedFileID = grid.GetRowKey(rowIndex);
        if (uploadedFileID) {
            const url = `OpenFile.ashx?UploadedFileID=${uploadedFileID}`;
            window.open(url, '_blank');
        }
    }
</script>
<style>
    .msg-box {
    display: block;
    margin: 15px auto;
    padding: 12px 20px;
    width: 85%;
    border-radius: 6px;
    text-align: center;
    font-size: 13px;
    box-shadow: 0 4px 10px rgba(0,0,0,0.1);
}

.msg-info {
    background-color: #e7f3fe;
    color: #0c5460;
    border: 1px solid #b8daff;
}

.msg-success {
    background-color: #d4edda;
    color: #155724;
    border: 1px solid #c3e6cb;
}

.msg-error {
    background-color: #f8d7da;
    color: #721c24;
    border: 1px solid #f5c6cb;
}

.msg-warning {
    background-color: #fff3cd;
    color: #856404;
    border: 1px solid #ffeeba;

}

.msg-danger  { 
    background:#f8d7da; 
    color:#721c24; 
        border: 1px solid #ffeeba;

}
.msg-secondary {
    background: #f1f3f5;
    color: #495057;
      border: 1px solid #ffeeba;
}


</style>
<h4 style="margin:0% ; padding:0% ; background-color : gainsboro ">Ticket Details</h4>

<div style="background-color: gainsboro; width: 100%">
    <dx:ASPxButton ID="bUpdateTicketPopup" runat="server" Font-Size="X-Small" Text="Update" Width="80" Theme="Default" OnClick="bUpdateTicketPopup_Click">
        <Image IconID="dashboards_updatedataextract_svg_16x16">
        </Image>
    </dx:ASPxButton>

    <dx:ASPxButton ID="bTicketComplete" runat="server" Text="Complete" Font-Size="X-Small" Width="80" Theme="Default" OnClick="bTicketComplete_Click" CausesValidation="false">
        <Image IconID="outlookinspired_markcomplete_svg_16x16">
        </Image>
    </dx:ASPxButton>

    <dx:ASPxButton ID="bTicketCancel" runat="server" Text="Cancel" Font-Size="X-Small" Width="80" Theme="Default" OnClick="bTicketCancel_Click" CausesValidation="false">
        <Image IconID="outlookinspired_cancel_svg_16x16">
        </Image>
    </dx:ASPxButton>
    <dx:ASPxButton ID="bTicketApprovalPopup" runat="server" Text="Approval" Font-Size="X-Small" Width="80" Theme="Default" OnClick="bTicketApprovalPopup_Click">
        <Image IconID="businessobjects_bo_validation_svg_16x16">
        </Image>
    </dx:ASPxButton>
       <dx:ASPxButton ID="bTicketRejectPopup" runat="server" Text="Reject" Font-Size="X-Small" Width="80" Theme="Default" OnClick="bTicketRejectPopup_Click">
        <Image IconID="iconbuilder_actions_removecircled_svg_16x16">
        </Image>
    </dx:ASPxButton>

         <dx:ASPxButton ID="bReopenTicketPopup" runat="server" Text="Reopen Ticket" Font-Size="X-Small" Width="80" Theme="Default" OnClick="bReopenTicketPopup_Click" >
        <Image IconID="richedit_undo_svg_16x16">
        </Image>
    </dx:ASPxButton>
      <dx:ASPxButton ID="bopenTicketPopup" runat="server" Text="Open & Assign" Font-Size="X-Small" Width="80" Theme="Default" OnClick="bopenTicketPopup_Click" >
      <Image IconID="people_assignto_16x16">
       </Image>
      </dx:ASPxButton>
    <dx:ASPxButton ID="PrintTicket" runat="server" Text="Print" Font-Size="X-Small" Width="80" Theme="Default" OnClick="PrintTicket_Click" CausesValidation="false">
        <Image IconID="print_print_16x16" />
    </dx:ASPxButton>
    <dx:ASPxButton ID="TicketRatingPopup" runat="server" Text="Rating" Font-Size="X-Small" Width="80" Theme="Default" OnClick="bTicketRatingPopup_Click" CausesValidation="false">
        <Image IconID="iconbuilder_actions_rating_svg_16x16" />
    </dx:ASPxButton>
</div>
<hr style="background-color: orangered; color: orangered; height: 3px" />

<dx:ASPxPopupControl ID="PopupControl6" runat="server" ShowOnPageLoad="false" ClientInstanceName="modal1" HeaderText="Confirmation Message" CloseOnEscape="false" CloseAction="CloseButton" ShowFooter="true" Font-Size="Small">
    <ContentStyle Paddings-Padding="0" Paddings-PaddingTop="12">
        <Paddings Padding="0px" PaddingTop="12px" PaddingLeft="20%" PaddingBottom="12px"></Paddings>
    </ContentStyle>
    <SettingsAdaptivity Mode="Always" VerticalAlign="WindowCenter" MaxWidth="30%" />
    <ContentCollection>
        <dx:PopupControlContentControl>
                        <dx:ASPxLabel ID="ASPxLabel5" runat="server" Font-Size="Small" Font-Bold="true"
                Text="Are you sure you want to open this ticket? " Border-BorderStyle="None">
            </dx:ASPxLabel>
            <br />

                        <dx:ASPxLabel ID="ASPxLabel4" runat="server" Font-Size="Small" Font-Bold="true"
                Text="Assign TO " Border-BorderStyle="None">
            </dx:ASPxLabel>
                        <br />

    <dx:ASPxComboBox ID="AssignComboBoxLst2" runat="server" EnableMultiSelect="False" DropDownStyle="DropDown" Font-Size="X-Small">
                                                         <ValidationSettings RequiredField-IsRequired="true" Display="Dynamic">
                                                            <RequiredField IsRequired="True"></RequiredField>
                                                        </ValidationSettings>
        </dx:ASPxComboBox>
                 <br />

         <dx:ASPxLabel ID="AssignchecK2" runat="server" Text="" Font-Size="1pc"></dx:ASPxLabel>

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
                                        <dx:ASPxButton ID="bopenTicketCancelPopup" runat="server" CssClass="cancelButton" Text="Cancel" AutoPostBack="false" Width="80" Theme="Default" Font-Size="X-Small" OnClick="bopenTicketCancelPopup_Click">
                                            <ClientSideEvents Click="function(s, e) { modal1.Hide(); }" />
                                            <Image IconID="actions_cancel_16x16"></Image>
                                        </dx:ASPxButton>
                                        <dx:ASPxButton ID="bopenTicket" runat="server" Text="Open Ticket " Font-Size="X-Small" Width="80" Theme="Default" OnClick="bopenTicket_Click">
                                            <Image IconID="iconbuilder_actions_flag_svg_16x16">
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



<dx:ASPxPopupControl ID="ASPxPopupControl1" runat="server" ShowOnPageLoad="false" ClientInstanceName="modal1" HeaderText="Confirmation Message" CloseOnEscape="false" CloseAction="CloseButton" ShowFooter="true" Font-Size="Small">
    <ContentStyle Paddings-Padding="0" Paddings-PaddingTop="12">
        <Paddings Padding="0px" PaddingTop="12px" PaddingLeft="20%" PaddingBottom="12px"></Paddings>
    </ContentStyle>
    <SettingsAdaptivity Mode="Always" VerticalAlign="WindowCenter" MaxWidth="30%" />
    <ContentCollection>
        <dx:PopupControlContentControl>
            <dx:ASPxLabel ID="ASPxLabel3" runat="server" Font-Size="Small" Font-Bold="true"
                Text="Are you sure you want to reopen this ticket? " Border-BorderStyle="None">
            </dx:ASPxLabel>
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
                                        <dx:ASPxButton ID="bReopenTicketCancelPopup" runat="server" CssClass="cancelButton" Text="Cancel" AutoPostBack="false" Width="80" Theme="Default" Font-Size="X-Small" OnClick="bReopenTicketCancelPopup_Click">
                                            <ClientSideEvents Click="function(s, e) { modal1.Hide(); }" />
                                            <Image IconID="actions_cancel_16x16"></Image>
                                        </dx:ASPxButton>
                                        <dx:ASPxButton ID="bReopenTicket" runat="server" Text="Reopen Ticket" Font-Size="X-Small" Width="80" Theme="Default" OnClick="bReopenTicket_Click">
                                             <Image IconID="richedit_undo_svg_16x16"> </Image>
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



<dx:ASPxPopupControl ID="PopupControl" runat="server" ShowOnPageLoad="false" ClientInstanceName="modal1" HeaderText="Confirmation Message" CloseOnEscape="false" CloseAction="CloseButton" ShowFooter="true" Font-Size="Small">
    <ContentStyle Paddings-Padding="0" Paddings-PaddingTop="12">
        <Paddings Padding="0px" PaddingTop="12px" PaddingLeft="30%" PaddingBottom="12px"></Paddings>
    </ContentStyle>
    <SettingsAdaptivity Mode="Always" VerticalAlign="WindowCenter" MaxWidth="30%" />
    <ContentCollection>
        <dx:PopupControlContentControl>
            <dx:ASPxLabel ID="txtConfirmationmessage" runat="server" Font-Size="Small" Font-Bold="true"
                Text="Do you want to approve this ticket ? " Border-BorderStyle="None">
            </dx:ASPxLabel>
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
                                        <dx:ASPxButton ID="bTicketApprovalCancelPopup" runat="server" CssClass="cancelButton" Text="Close" AutoPostBack="false" Width="80" Theme="Default" Font-Size="X-Small" OnClick="bTicketApprovalCancelPopup_Click">
                                            <ClientSideEvents Click="function(s, e) { modal1.Hide(); }" />
                                            <Image IconID="actions_cancel_16x16"></Image>
                                        </dx:ASPxButton>
                                        <dx:ASPxButton ID="bTicketApproval" runat="server" Text="Approval" Font-Size="X-Small" Width="80" Theme="Default" OnClick="bTicketApproval_Click">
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
<dx:ASPxPopupControl ID="PopupControl1" runat="server" ShowOnPageLoad="false" ClientInstanceName="modal1" HeaderText="Confirmation Message" CloseOnEscape="false" CloseAction="CloseButton" ShowFooter="true" Font-Size="Small">
    <ContentStyle Paddings-Padding="0" Paddings-PaddingTop="12">
        <Paddings Padding="0px" PaddingTop="12px" PaddingLeft="20%" PaddingBottom="12px"></Paddings>
    </ContentStyle>
    <SettingsAdaptivity Mode="Always" VerticalAlign="WindowCenter" MaxWidth="30%" />
    <ContentCollection>
        <dx:PopupControlContentControl>
            <dx:ASPxLabel ID="ASPxLabel1" runat="server" Font-Size="Small" Font-Bold="true"
                Text="Are you sure you want to update the data ? " Border-BorderStyle="None">
            </dx:ASPxLabel>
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
                                        <dx:ASPxButton ID="bUpdateTicketCancelPopup" runat="server" CssClass="cancelButton" Text="Close" AutoPostBack="false" Width="80"
                                            Theme="Default" Font-Size="X-Small" OnClick="bUpdateTicketCancelPopup_Click">
                                            <ClientSideEvents Click="function(s, e) { modal1.Hide(); }" />
                                            <Image IconID="actions_cancel_16x16"></Image>
                                        </dx:ASPxButton>
                                        <dx:ASPxButton ID="bUpdateTicket" runat="server" Font-Size="X-Small" Text="Update" Width="80" Theme="Default" OnClick="bUpdateTicket_Click">
                                            <Image IconID="dashboards_updatedataextract_svg_16x16">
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
<dx:ASPxPopupControl ID="PopupControl2" runat="server" ShowOnPageLoad="false" ClientInstanceName="modal1" HeaderText="Ticket Rating" CloseOnEscape="false" CloseAction="CloseButton" ShowFooter="true" Font-Size="Small">
    <ContentStyle Paddings-Padding="0" Paddings-PaddingTop="12">
        <Paddings Padding="0px" PaddingTop="0px" PaddingLeft="18%" PaddingBottom="0px"></Paddings>
    </ContentStyle>
    <SettingsAdaptivity Mode="Always" VerticalAlign="WindowCenter" MaxWidth="15%" />
    <ContentCollection>
        <dx:PopupControlContentControl>
            <dx:ASPxRatingControl ID="TicketRating" runat="server" Theme="Default">
            </dx:ASPxRatingControl>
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
                                        <dx:ASPxButton ID="bTicketRatingCancelPopup" runat="server" CssClass="cancelButton" Text="Close" AutoPostBack="false" Width="80"
                                            Theme="Default" Font-Size="X-Small" OnClick="bTicketRatingCancelPopup_Click">
                                            <ClientSideEvents Click="function(s, e) { modal1.Hide(); }" />
                                            <Image IconID="actions_cancel_16x16"></Image>
                                        </dx:ASPxButton>
                                        <dx:ASPxButton ID="bTicketRating" runat="server" Font-Size="X-Small" Text="OK" Width="80" Theme="Default" OnClick="bTicketRating_Click">
                                            <Image IconID="actions_apply_16x16"></Image>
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
<dx:ASPxPopupControl ID="PopupControl3" runat="server" ShowOnPageLoad="false" ClientInstanceName="modal1" HeaderText="Confirmation Message" CloseOnEscape="false" CloseAction="CloseButton" ShowFooter="true" Font-Size="Small">
    <ContentStyle Paddings-Padding="0" Paddings-PaddingTop="12">
        <Paddings Padding="0px" PaddingTop="12px" PaddingLeft="20%" PaddingBottom="12px"></Paddings>
    </ContentStyle>
    <SettingsAdaptivity Mode="Always" VerticalAlign="WindowCenter" MaxWidth="30%" />
    <ContentCollection>
        <dx:PopupControlContentControl>
            <dx:ASPxLabel ID="ASPxLabel2" runat="server" Font-Size="Small" Font-Bold="true"
                Text="Are you sure you want to Reject the Ticket ? " Border-BorderStyle="None">
            </dx:ASPxLabel>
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
                                        <dx:ASPxButton ID="bRejectTicketCancelPopup" runat="server" CssClass="cancelButton" Text="Close" AutoPostBack="false" Width="80"
                                            Theme="Default" Font-Size="X-Small" OnClick="bRejectTicketCancelPopup_Click">
                                            <ClientSideEvents Click="function(s, e) { modal1.Hide(); }" />
                                            <Image IconID="actions_cancel_16x16"></Image>
                                        </dx:ASPxButton>
                                        <dx:ASPxButton ID="bRejectTicket" runat="server" Font-Size="X-Small" Text="Reject" Width="80" Theme="Default" OnClick="bRejectTicket_Click">
                                        <Image IconID="iconbuilder_actions_removecircled_svg_16x16">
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




<dx:ASPxLabel ID="MessageTxt" runat="server"
    CssClass="msg-box msg-info"
    Font-Size="Small"
    Font-Bold="true">
</dx:ASPxLabel>

<dx:ASPxPageControl ID="ASPxPageControl1" runat="server" Width="100%" Height="350px"
    CssClass="dxtcFixed dxtcAligned horizontal-center-aligned" TabAlign="Justify" ActiveTabIndex="0" EnableTabScrolling="True" Theme="Default" Font-Bold="true" Font-Size="X-Small" >
    <TabStyle Paddings-PaddingLeft="50px" Paddings-PaddingRight="50px" >
        <Paddings PaddingLeft="50px" PaddingRight="50px" PaddingTop="0px"></Paddings>
        
    </TabStyle>
    <ContentStyle>
        <Paddings PaddingLeft="20px" />
    </ContentStyle>

    <TabPages>
        <dx:TabPage Text="Ticket Information">
            <ActiveTabStyle >
            </ActiveTabStyle>
            <ContentCollection>
                <dx:ContentControl ID="ContentControl1" runat="server">
                    <div style="display: flex; justify-content: flex-start; gap: 35px;">
     
                        <dx:ASPxFormLayout runat="server" ID="formLayout" CssClass="formLayout" Font-Size="X-Small" BackColor="White" Width="90%">
                            <SettingsAdaptivity AdaptivityMode="SingleColumnWindowLimit" SwitchToSingleColumnAtWindowInnerWidth="700" />
                            <Items>
                                <dx:LayoutGroup Caption="Ticket" ColCount="2" GroupBoxDecoration="None" UseDefaultPaddings="false" >
                                    <Paddings PaddingTop="0px"></Paddings>
                                    <GroupBoxStyle>
                                        <Caption Font-Bold="true" />
                                    </GroupBoxStyle>
                                    <Items>
                   
                                        <dx:LayoutItem Caption="Requested By" >
                                            <LayoutItemNestedControlCollection>
                                                <dx:LayoutItemNestedControlContainer>
                                                    <dx:ASPxComboBox ID="RequestedbyLst" runat="server" Font-Size="X-Small">
                                                        <ValidationSettings RequiredField-IsRequired="true" Display="Dynamic">
                                                            <RequiredField IsRequired="True"></RequiredField>
                                                        </ValidationSettings>
                                                    </dx:ASPxComboBox>
                                                </dx:LayoutItemNestedControlContainer>
                                            </LayoutItemNestedControlCollection>

                                        </dx:LayoutItem>

                                        <dx:LayoutItem Caption="Business Unit" >
                                            <LayoutItemNestedControlCollection>
                                                <dx:LayoutItemNestedControlContainer>
                                                    <dx:ASPxComboBox ID="BusinessUnitLst" runat="server" Font-Size="X-Small">
                                                        <ValidationSettings RequiredField-IsRequired="true" Display="Dynamic">
                                                            <RequiredField IsRequired="True"></RequiredField>
                                                        </ValidationSettings>
                                                    </dx:ASPxComboBox>
                                                </dx:LayoutItemNestedControlContainer>
                                            </LayoutItemNestedControlCollection>

                                        </dx:LayoutItem>
                                        <dx:LayoutItem Caption="Department">
                                            <LayoutItemNestedControlCollection>
                                                <dx:LayoutItemNestedControlContainer>
                                                    <dx:ASPxComboBox ID="DepartmentLst" runat="server" Font-Size="X-Small">
                                                        <ValidationSettings RequiredField-IsRequired="true" Display="Dynamic">
                                                            <RequiredField IsRequired="True"></RequiredField>
                                                        </ValidationSettings>
                                                    </dx:ASPxComboBox>
                                                </dx:LayoutItemNestedControlContainer>
                                            </LayoutItemNestedControlCollection>
                                        </dx:LayoutItem>
                                        <dx:LayoutItem Caption="To Department" Visible="false">
                                            <LayoutItemNestedControlCollection>
                                                <dx:LayoutItemNestedControlContainer>
                                                    <dx:ASPxComboBox ID="ToDepartmentLst" runat="server" Font-Size="X-Small">
                                                        <ValidationSettings RequiredField-IsRequired="true" Display="Dynamic">
                                                            <RequiredField IsRequired="True"></RequiredField>
                                                        </ValidationSettings>
                                                    </dx:ASPxComboBox>
                                                </dx:LayoutItemNestedControlContainer>
                                            </LayoutItemNestedControlCollection>
                                        </dx:LayoutItem>
                                                                   <dx:LayoutItem Caption="Issue Type">
                                            <LayoutItemNestedControlCollection>
                                                <dx:LayoutItemNestedControlContainer>
                                                      <dx:ASPxComboBox ID="IssueTypeLst" runat="server"  Font-Size="X-Small">
                                                                           <ValidationSettings RequiredField-IsRequired="true" Display="Dynamic">
                                                            <RequiredField IsRequired="True"></RequiredField>
                                                        </ValidationSettings>
                                                        </dx:ASPxComboBox>
                                                </dx:LayoutItemNestedControlContainer>
                                            </LayoutItemNestedControlCollection>
                                        </dx:LayoutItem>
                                        <dx:LayoutItem Caption="Priority">
                                            <LayoutItemNestedControlCollection>
                                                <dx:LayoutItemNestedControlContainer>
                                                    <dx:ASPxComboBox ID="PriorityLst" runat="server" Font-Size="X-Small">
                                                    </dx:ASPxComboBox>
                                                </dx:LayoutItemNestedControlContainer>
                                            </LayoutItemNestedControlCollection>
                                        </dx:LayoutItem>

                         
                                        <dx:LayoutItem Caption="Start Date">
                                            <LayoutItemNestedControlCollection>
                                                <dx:LayoutItemNestedControlContainer>
                                                    <dx:ASPxDateEdit runat="server" ID="StartDate" DateOnError="Null" Font-Size="X-Small" EditFormat="Custom" EditFormatString="dd/MM/yyyy hh:mm:ss tt">
                                                        <TimeSectionProperties Visible="True" />
                                                    </dx:ASPxDateEdit>
                                                </dx:LayoutItemNestedControlContainer>
                                            </LayoutItemNestedControlCollection>
                                        </dx:LayoutItem>

                                        <dx:LayoutItem Caption="Due Date">
                                            <LayoutItemNestedControlCollection>
                                                <dx:LayoutItemNestedControlContainer>
                                                    <dx:ASPxDateEdit runat="server" ID="DueDate" DateOnError="Null" Font-Size="X-Small" EditFormat="Custom" EditFormatString="dd/MM/yyyy hh:mm:ss tt">
                                                        <TimeSectionProperties Visible="True" />
                                                    </dx:ASPxDateEdit>
                                                </dx:LayoutItemNestedControlContainer>
                                            </LayoutItemNestedControlCollection>
                                        </dx:LayoutItem>

                                        <dx:LayoutItem Caption="Assign">
                                            <LayoutItemNestedControlCollection>
                                                <dx:LayoutItemNestedControlContainer>
                                                    <dx:ASPxComboBox ID="AssignComboBoxLst" runat="server" EnableMultiSelect="False" DropDownStyle="DropDown" Font-Size="X-Small">
                                                    </dx:ASPxComboBox>

                                                    <dx:ASPxButton ID="AssignButton" runat="server" Text="Assign" Width="100" Theme="Default" OnClick="AssignButton_Click" CausesValidation="false">
                                                        <Image IconID="people_assignto_16x16">
                                                        </Image>
                                                    </dx:ASPxButton>
                                                    <dx:ASPxLabel ID="AssignchecK" runat="server" Text="" Font-Size="1pc"></dx:ASPxLabel>
                                                </dx:LayoutItemNestedControlContainer>
                                            </LayoutItemNestedControlCollection>
                                        </dx:LayoutItem>

                                        <dx:LayoutItem Caption="Subject" Width="100%">
                                            <LayoutItemNestedControlCollection>
                                                <dx:LayoutItemNestedControlContainer>
                                                    <dx:ASPxTextBox runat="server" ID="SubjectTxt" Font-Size="X-Small">
                                                        <ValidationSettings RequiredField-IsRequired="true" Display="Dynamic">
                                                            <RequiredField IsRequired="True"></RequiredField>
                                                        </ValidationSettings>
                                                    </dx:ASPxTextBox>
                                                </dx:LayoutItemNestedControlContainer>
                                            </LayoutItemNestedControlCollection>
                                        </dx:LayoutItem>
                                        <dx:LayoutItem Caption="Description" Width="100%" Paddings-PaddingTop="20px">
                                            <LayoutItemNestedControlCollection>
                                                <dx:LayoutItemNestedControlContainer>
                                                    <dx:ASPxHtmlEditor ID="DescriptionTxt" runat="server" Font-Size="X-Small" Width="99%">
                                                        <SettingsHtmlEditing>
                                                            <PasteFiltering Attributes="class"></PasteFiltering>
                                                        </SettingsHtmlEditing>
                                                    </dx:ASPxHtmlEditor>

                                                    <asp:TextBox ID="DescriptionTextOutput" Font-Size="X-Small" runat="server" TextMode="MultiLine" Width="100%" Height="300px" Visible="false" ReadOnly="true"></asp:TextBox>
                                                </dx:LayoutItemNestedControlContainer>
                                            </LayoutItemNestedControlCollection>

                                            <Paddings PaddingTop="20px"></Paddings>
                                        </dx:LayoutItem>
                                        <dx:LayoutItem Caption="Notes :" Width="100%" Paddings-PaddingTop="20px">
                                            <LayoutItemNestedControlCollection>
                                                <dx:LayoutItemNestedControlContainer>
                                                    <dx:ASPxMemo ID="NotesTxt" runat="server" Rows="10" Font-Size="X-Small">
                                                    </dx:ASPxMemo>
                                                </dx:LayoutItemNestedControlContainer>
                                            </LayoutItemNestedControlCollection>

                                            <Paddings PaddingTop="20px"></Paddings>
                                        </dx:LayoutItem>

                      
                                    </Items>
                                </dx:LayoutGroup>
                            </Items>
                        </dx:ASPxFormLayout>
                        <div style="justify-content: flex-start; gap: 35px;">
                            <dx:ASPxFormLayout runat="server" ID="ASPxFormLayout10" CssClass="formLayout" Font-Size="X-Small" Font-Bold="true" Theme="RedWine" Width="100%" Height="10%">
                                <SettingsAdaptivity AdaptivityMode="SingleColumnWindowLimit" SwitchToSingleColumnAtWindowInnerWidth="700" />
                                <Items>
                                    <dx:LayoutGroup Caption="Ticket Category" ColCount="1" GroupBoxDecoration="HeadingLine" UseDefaultPaddings="false" Paddings-PaddingTop="10">
                                        <Paddings PaddingTop="0px"></Paddings>
                                        <GroupBoxStyle>
                                            <Caption Font-Bold="true" />
                                        </GroupBoxStyle>
                                        <Items>
                                            <dx:LayoutItem Caption="Category">
                                                <LayoutItemNestedControlCollection>
                                                    <dx:LayoutItemNestedControlContainer>
                                                     <dx:ASPxComboBox ID="categoryLst" runat="server" Font-Size="X-Small" Font-Bold="true"   AutoPostBack="true">
                                                    </dx:ASPxComboBox>   
                                                    </dx:LayoutItemNestedControlContainer>
                                                </LayoutItemNestedControlCollection>
                                            </dx:LayoutItem>
                                            <dx:LayoutItem Caption="Sub Category">
                                                <LayoutItemNestedControlCollection>
                                                    <dx:LayoutItemNestedControlContainer>
                                                     <dx:ASPxComboBox ID="SubCategoryLst" runat="server" Font-Size="X-Small" Font-Bold="true" >
                                                    </dx:ASPxComboBox> 
                                                    </dx:LayoutItemNestedControlContainer>
                                                </LayoutItemNestedControlCollection>
                                            </dx:LayoutItem>
                                        </Items>
                                    </dx:LayoutGroup>
                                </Items>
                            </dx:ASPxFormLayout>
                            <dx:ASPxFormLayout runat="server" ID="ASPxFormLayout3" CssClass="formLayout" Font-Size="X-Small" Font-Bold="true" Theme="RedWine" Width="100%" Height="15%">
                                <SettingsAdaptivity AdaptivityMode="SingleColumnWindowLimit" SwitchToSingleColumnAtWindowInnerWidth="700" />
                                <Items>
                                    <dx:LayoutGroup Caption="Ticket Details" ColCount="1" GroupBoxDecoration="HeadingLine" UseDefaultPaddings="false" Paddings-PaddingTop="10">
                                        <Paddings PaddingTop="0px"></Paddings>
                                        <GroupBoxStyle>
                                            <Caption Font-Bold="true" />
                                        </GroupBoxStyle>
                                        <Items>
                                            <dx:LayoutItem Caption="Ticket ID">
                                                <LayoutItemNestedControlCollection>
                                                    <dx:LayoutItemNestedControlContainer>
                                                        <dx:ASPxTextBox runat="server" ID="TicketIDTxt" Font-Bold="true"  ReadOnly="true" Border-BorderStyle="None" Font-Size="X-Small">
                                                            <Border BorderStyle="None"></Border>
                                                        </dx:ASPxTextBox>
                                                    </dx:LayoutItemNestedControlContainer>
                                                </LayoutItemNestedControlCollection>
                                            </dx:LayoutItem>
                                            <dx:LayoutItem Caption="Ticket NO">
                                                <LayoutItemNestedControlCollection>
                                                    <dx:LayoutItemNestedControlContainer>
                                                        <dx:ASPxTextBox runat="server" ID="TicketNOTxt" Font-Bold="true"  ReadOnly="true" Border-BorderStyle="None" Font-Size="X-Small">
                                                            <Border BorderStyle="None"></Border>
                                                        </dx:ASPxTextBox>
                                                    </dx:LayoutItemNestedControlContainer>
                                                </LayoutItemNestedControlCollection>
                                            </dx:LayoutItem>
                                               <dx:LayoutItem Caption="Reopen NO">
                                                <LayoutItemNestedControlCollection>
                                                    <dx:LayoutItemNestedControlContainer>
                                                        <dx:ASPxTextBox runat="server" ID="ReopenTicketNOTxt" Font-Bold="true" ReadOnly="true" Border-BorderStyle="None" Font-Size="X-Small">
                                                            <Border BorderStyle="None"></Border>
                                                        </dx:ASPxTextBox>
                                                    </dx:LayoutItemNestedControlContainer>
                                                </LayoutItemNestedControlCollection>
                                            </dx:LayoutItem>
                                            <dx:LayoutItem Caption="State">
                                                <LayoutItemNestedControlCollection>
                                                    <dx:LayoutItemNestedControlContainer>
                                                        <dx:ASPxComboBox ID="StateLst" runat="server" Font-Bold="true" Font-Size="X-Small">
                                                            <ValidationSettings RequiredField-IsRequired="true" Display="Dynamic">
                                                                <RequiredField IsRequired="True"></RequiredField>
                                                            </ValidationSettings>
                                                        </dx:ASPxComboBox>
                                                    </dx:LayoutItemNestedControlContainer>
                                                </LayoutItemNestedControlCollection>
                                            </dx:LayoutItem>
                                            <dx:LayoutItem Caption="Created By">
                                                <LayoutItemNestedControlCollection>
                                                    <dx:LayoutItemNestedControlContainer>
                                                        <dx:ASPxTextBox runat="server" ID="CreatedByTxt" Font-Bold="true"  ReadOnly="true" Border-BorderStyle="None" Font-Size="X-Small">
                                                            <Border BorderStyle="None"></Border>
                                                        </dx:ASPxTextBox>
                                                    </dx:LayoutItemNestedControlContainer>
                                                </LayoutItemNestedControlCollection>
                                            </dx:LayoutItem>
                                            <dx:LayoutItem Caption="Created On">
                                                <LayoutItemNestedControlCollection>
                                                    <dx:LayoutItemNestedControlContainer>
                                                        <dx:ASPxTextBox runat="server" ID="CreatedOnTxt" Font-Bold="true" ReadOnly="true" Border-BorderStyle="None" Font-Size="X-Small">
                                                            <Border BorderStyle="None"></Border>
                                                        </dx:ASPxTextBox>
                                                    </dx:LayoutItemNestedControlContainer>
                                                </LayoutItemNestedControlCollection>
                                            </dx:LayoutItem>
                                            <dx:LayoutItem Caption="Modify By">
                                                <LayoutItemNestedControlCollection>
                                                    <dx:LayoutItemNestedControlContainer>
                                                        <dx:ASPxTextBox runat="server" ID="ModifyByTxt" Font-Bold="true" ReadOnly="true" Border-BorderStyle="None" Font-Size="X-Small">
                                                            <Border BorderStyle="None"></Border>
                                                        </dx:ASPxTextBox>
                                                    </dx:LayoutItemNestedControlContainer>
                                                </LayoutItemNestedControlCollection>
                                            </dx:LayoutItem>
                                            <dx:LayoutItem Caption="Modify On">
                                                <LayoutItemNestedControlCollection>
                                                    <dx:LayoutItemNestedControlContainer>
                                                        <dx:ASPxTextBox runat="server" ID="ModifyOnTxt" Font-Bold="true" ReadOnly="true" Border-BorderStyle="None" Font-Size="X-Small">
                                                            <Border BorderStyle="None"></Border>
                                                        </dx:ASPxTextBox>
                                                    </dx:LayoutItemNestedControlContainer>
                                                </LayoutItemNestedControlCollection>
                                            </dx:LayoutItem>
                                            <dx:LayoutItem Caption="Approved by">
                                                <LayoutItemNestedControlCollection>
                                                    <dx:LayoutItemNestedControlContainer>
                                                        <dx:ASPxTextBox runat="server" ID="ApprovedbyTxt" Font-Bold="true" ReadOnly="true" Border-BorderStyle="None" Font-Size="X-Small">
                                                            <Border BorderStyle="None"></Border>
                                                        </dx:ASPxTextBox>
                                                    </dx:LayoutItemNestedControlContainer>
                                                </LayoutItemNestedControlCollection>
                                            </dx:LayoutItem>
                                            <dx:LayoutItem Caption="Approved On">
                                                <LayoutItemNestedControlCollection>
                                                    <dx:LayoutItemNestedControlContainer>
                                                        <dx:ASPxTextBox runat="server" ID="ApprovedOnTxt" Font-Bold="true" ReadOnly="true" Border-BorderStyle="None" Font-Size="X-Small">
                                                            <Border BorderStyle="None"></Border>
                                                        </dx:ASPxTextBox>
                                                    </dx:LayoutItemNestedControlContainer>
                                                </LayoutItemNestedControlCollection>
                                            </dx:LayoutItem>

                                                   <dx:LayoutItem Caption="Rejected by">
                                                <LayoutItemNestedControlCollection>
                                                    <dx:LayoutItemNestedControlContainer>
                                                        <dx:ASPxTextBox runat="server" ID="RejectedbyTxt" Font-Bold="true" ReadOnly="true" Border-BorderStyle="None" Font-Size="X-Small">
                                                            <Border BorderStyle="None"></Border>
                                                        </dx:ASPxTextBox>
                                                    </dx:LayoutItemNestedControlContainer>
                                                </LayoutItemNestedControlCollection>
                                            </dx:LayoutItem>
                                            <dx:LayoutItem Caption="Rejected  On">
                                                <LayoutItemNestedControlCollection>
                                                    <dx:LayoutItemNestedControlContainer>
                                                        <dx:ASPxTextBox runat="server" ID="RejectedOnTxt" Font-Bold="true" ReadOnly="true" Border-BorderStyle="None" Font-Size="X-Small">
                                                            <Border BorderStyle="None"></Border>
                                                        </dx:ASPxTextBox>
                                                    </dx:LayoutItemNestedControlContainer>
                                                </LayoutItemNestedControlCollection>
                                            </dx:LayoutItem>
                                        </Items>
                                    </dx:LayoutGroup>
                                </Items>
                            </dx:ASPxFormLayout>
           
                            <dx:ASPxFormLayout runat="server" ID="ASPxFormLayout6" CssClass="formLayout" Font-Size="X-Small" Font-Bold="true" Theme="RedWine" Width="100%" Height="5%">
                                <SettingsAdaptivity AdaptivityMode="SingleColumnWindowLimit" SwitchToSingleColumnAtWindowInnerWidth="700" />
                                <Items>
                                    <dx:LayoutGroup Caption="Assign Ticket " ColCount="1" GroupBoxDecoration="HeadingLine" UseDefaultPaddings="false">
                                        <Paddings PaddingTop="0px"></Paddings>
                                        <GroupBoxStyle>
                                            <Caption Font-Bold="true" />
                                        </GroupBoxStyle>
                                        <Items>

                                            <dx:LayoutItem Caption="Assign To">
                                                <LayoutItemNestedControlCollection>
                                                    <dx:LayoutItemNestedControlContainer>
                                                        <dx:ASPxListBox ID="AssignToListBox" runat="server" Font-Bold="true" Height="60px" EnableScrolling="True" Font-Size="X-Small" Border-BorderStyle="None"></dx:ASPxListBox>
                                                    </dx:LayoutItemNestedControlContainer>
                                                </LayoutItemNestedControlCollection>
                                            </dx:LayoutItem>
                                        </Items>
                                    </dx:LayoutGroup>
                                </Items>
                            </dx:ASPxFormLayout>
                            <dx:ASPxFormLayout runat="server" ID="ASPxFormLayout7" CssClass="formLayout" Font-Size="X-Small" Font-Bold="true"  Width="100%" Height="5%">
                                <SettingsAdaptivity AdaptivityMode="SingleColumnWindowLimit" SwitchToSingleColumnAtWindowInnerWidth="700" />
                                <Items>
                                    <dx:LayoutGroup Caption="Lead Time" ColCount="1" GroupBoxDecoration="HeadingLine" UseDefaultPaddings="false">
                                        <Paddings PaddingTop="0px"></Paddings>
                                        <GroupBoxStyle>
                                            <Caption Font-Bold="true" />
                                        </GroupBoxStyle>
                                        <Items>
                                            <dx:LayoutItem Caption="Lead Time">
                                                <LayoutItemNestedControlCollection>
                                                    <dx:LayoutItemNestedControlContainer>
                                                        <dx:ASPxLabel ID="Days" runat="server" Font-Size="X-Small" Font-Bold="true"></dx:ASPxLabel>
                                                        <br />
                                                        <dx:ASPxLabel ID="Hours" runat="server" Font-Size="X-Small" Font-Bold="true"></dx:ASPxLabel>
                                                         <br />
                                                        <dx:ASPxLabel ID="Minutes" runat="server" Font-Size="X-Small" Font-Bold="true"></dx:ASPxLabel>
                                                        <br />
                                                        <dx:ASPxLabel ID="Seconds" runat="server" Font-Size="X-Small" Font-Bold="true"></dx:ASPxLabel>
                                                    </dx:LayoutItemNestedControlContainer>
                                                </LayoutItemNestedControlCollection>
                                            </dx:LayoutItem>
                                        </Items>
                                    </dx:LayoutGroup>
                                </Items>
                            </dx:ASPxFormLayout>
                            <dx:ASPxFormLayout runat="server" ID="ASPxFormLayout11" CssClass="formLayout" Font-Size="X-Small" Font-Bold="true" Theme="RedWine" Width="100%" Height="10%">
                                <SettingsAdaptivity AdaptivityMode="SingleColumnWindowLimit" SwitchToSingleColumnAtWindowInnerWidth="700" />
                                <Items>
                                    <dx:LayoutGroup Caption="Ticket Rating" ColCount="1" GroupBoxDecoration="HeadingLine" UseDefaultPaddings="false">
                                        <Paddings PaddingTop="0px"></Paddings>
                                        <GroupBoxStyle>
                                            <Caption Font-Bold="true" />
                                        </GroupBoxStyle>
                                        <Items>
                                            <dx:LayoutItem Caption="">
                                                <LayoutItemNestedControlCollection>
                                                    <dx:LayoutItemNestedControlContainer>
                                                        <dx:ASPxRatingControl ID="TicketRatingView" runat="server" ReadOnly="true" BackColor="White" Theme="Default"></dx:ASPxRatingControl>
                                                    </dx:LayoutItemNestedControlContainer>
                                                </LayoutItemNestedControlCollection>
                                            </dx:LayoutItem>
                                        </Items>
                                    </dx:LayoutGroup>
                                </Items>
                            </dx:ASPxFormLayout>
                        </div>
                    </div>
                </dx:ContentControl>
            </ContentCollection>
        </dx:TabPage>
        <dx:TabPage Text="Attachments">
            <ActiveTabStyle >
            </ActiveTabStyle>
            <ContentCollection>
                <dx:ContentControl ID="ContentControl2" runat="server">
                    <dx:ASPxFormLayout runat="server" ID="ASPxFormLayout1" CssClass="formLayout" Font-Size="X-Small">
                        <SettingsAdaptivity AdaptivityMode="SingleColumnWindowLimit" SwitchToSingleColumnAtWindowInnerWidth="700" />
                        <Items>
                            <dx:LayoutGroup Caption="Attachments " ColCount="1" GroupBoxDecoration="HeadingLine" UseDefaultPaddings="false" Paddings-PaddingTop="10">
                                <Paddings PaddingTop="10px"></Paddings>
                                <GroupBoxStyle>
                                    <Caption Font-Bold="true" />
                                </GroupBoxStyle>
                                <Items>
                                    <dx:LayoutItem Caption="">
                                        <LayoutItemNestedControlCollection>
                                            <dx:LayoutItemNestedControlContainer>
                                                <div class="row">
                                                    <dx:ASPxLabel ID="ErrorLabel" runat="server" Text="" ForeColor="Red" Font-Size="1pc"></dx:ASPxLabel>
                                                    <dx:ASPxLabel ID="SuccessLabel" runat="server" Text="" ForeColor="green" Font-Size="1pc"></dx:ASPxLabel>
                                                    <asp:FileUpload ID="FileUpload" runat="server" AllowMultiple="true" Theme="Metropolis" />
                                                    <dx:ASPxButton ID="bUpload" runat="server" Text="Attach" OnClick="bUpload_Click" Theme="Metropolis">
                                                        <Image IconID="mail_attachment_16x16">
                                                        </Image>
                                                    </dx:ASPxButton>
                                                </div>
                                            </dx:LayoutItemNestedControlContainer>
                                        </LayoutItemNestedControlCollection>
                                    </dx:LayoutItem>
                                    <dx:LayoutItem Caption="">
                                        <LayoutItemNestedControlCollection>
                                            <dx:LayoutItemNestedControlContainer>
                                      

                                                <dx:ASPxGridView ID="GridViewFiles" runat="server" Theme="SoftOrange" Font-Size="X-Small" AutoGenerateColumns="False" KeyFieldName="UploadedFileID">
                                                    <ClientSideEvents RowDblClick="onRowDblClick" />
                                                    <Columns>
                                                        <dx:GridViewDataTextColumn FieldName="UploadedFileID" Caption="UploadedFileID" Visible="false" />
                                                        <dx:GridViewDataTextColumn FieldName="FileName" Caption="File Name" />
                                                        <dx:GridViewDataTextColumn FieldName="HashFileName" Caption="Hash File Name" />
                                                        <dx:GridViewDataTextColumn FieldName="Extension" Caption="Extension" />
                                                            <dx:GridViewDataTextColumn FieldName="CreatedDate" Caption="Created on" ReadOnly="true">
                                                      <PropertiesTextEdit DisplayFormatString="dd/MM/yyyy hh:mm:ss tt" />
                                            </dx:GridViewDataTextColumn>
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
        <dx:TabPage Text="Reply">
            <ActiveTabStyle >
            </ActiveTabStyle>
            <ContentCollection>
                <dx:ContentControl ID="ContentControl3" runat="server">
                    <dx:ASPxFormLayout runat="server" ID="ASPxFormLayout2" CssClass="formLayout" Font-Size="X-Small">
                        <SettingsAdaptivity AdaptivityMode="SingleColumnWindowLimit" SwitchToSingleColumnAtWindowInnerWidth="700" />
                        <Items>
                            <dx:LayoutGroup Caption="Reply" ColCount="1" GroupBoxDecoration="HeadingLine" UseDefaultPaddings="false">
                                <Paddings></Paddings>
                                <GroupBoxStyle>
                                    <Caption Font-Bold="true" />
                                </GroupBoxStyle>
                                <Items>
                                    <dx:LayoutItem Caption="">
                                        <LayoutItemNestedControlCollection>
                                            <dx:LayoutItemNestedControlContainer>
                                                <dx:ASPxMemo ID="txtReply" runat="server" Rows="8" Font-Size="X-Small">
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
                                                <dx:ASPxButton ID="bReply" runat="server" Text="Send" Width="100" Theme="Metropolis" OnClick="bReply_Click">
                                                    <Image IconID="iconbuilder_actions_send_svg_16x16"></Image>
                                                </dx:ASPxButton>
                                                <asp:FileUpload ID="ReplyFileUpload" runat="server" AllowMultiple="false" Theme="Metropolis" />
                                               <dx:ASPxLabel ID="ErrorLabel2" runat="server" Text="" ForeColor="Red" Font-Size="1pc"></dx:ASPxLabel>
                                               <dx:ASPxLabel ID="SuccessLabel2" runat="server" Text="" ForeColor="green" Font-Size="1pc"></dx:ASPxLabel>
                                            </dx:LayoutItemNestedControlContainer>
                                        </LayoutItemNestedControlCollection>
                                    </dx:LayoutItem>
                                </Items>
                            </dx:LayoutGroup>
                        </Items>
                    </dx:ASPxFormLayout>
                    <dx:ASPxFormLayout runat="server" ID="ASPxFormLayout4" CssClass="formLayout" Font-Size="X-Small" Theme="Default">
                        <SettingsAdaptivity AdaptivityMode="SingleColumnWindowLimit" SwitchToSingleColumnAtWindowInnerWidth="700" />
                        <Items>
                            <dx:LayoutGroup Caption="Conversations" ColCount="1" GroupBoxDecoration="HeadingLine" UseDefaultPaddings="false">
                                <Paddings></Paddings>
                                <GroupBoxStyle>
                                    <Caption Font-Bold="true" />
                                </GroupBoxStyle>
                                <Items>
                                    <dx:LayoutItem Caption="">
                                        <LayoutItemNestedControlCollection>
                                            <dx:LayoutItemNestedControlContainer>

                                                <dx:ASPxCardView ID="CardView" ClientInstanceName="cardView" runat="server" KeyFieldName="ID" Font-Size="X-Small" Theme="PlasticBlue" EnableCardsCache="false" Width="100%">
                                                    <SettingsBehavior AllowSort="True" />
                                                    <SettingsPager EnableAdaptivity="true" Visible="True" />
                                                    <SettingsSearchPanel Visible="true" />
                                                    <SettingsPopup>
                                                        <FilterControl AutoUpdatePosition="False" />
                                                    </SettingsPopup>
                                                    <SettingsExport ExportSelectedCardsOnly="False" />
                                                    <Columns>
                                                        <dx:CardViewTextColumn FieldName="Ticket_ID" Visible="false" />
                                                        <dx:CardViewTextColumn FieldName="Reply_ID" Visible="false" />
                                                        <dx:CardViewTextColumn FieldName="CreatedBy" Caption="Reply By" />
                                                        <dx:CardViewDateColumn FieldName="CreatedDate" Caption="Reply Date" SortOrder="Ascending">
                                                            <DataItemTemplate>
                                                                <dx:ASPxLabel runat="server" Text='<%# Eval("CreatedDate", "{0:dd/MM/yyyy hh:mm:ss }") %>' />
                                                            </DataItemTemplate>
                                                        </dx:CardViewDateColumn>
                                                        <dx:CardViewMemoColumn FieldName="Reply" />
                                                           <dx:CardViewHyperLinkColumn FieldName="UploadedFileID" Caption="Attachment" VisibleIndex="5">
                                                            <DataItemTemplate>
                                                                <dx:ASPxHyperLink runat="server" Visible='<%# Eval("UploadedFileID") != null %>' Text="Download File"
                                                                    NavigateUrl='<%# "~/OpenFile.ashx?UploadedFileID=" + Eval("UploadedFileID") %>' Target="_blank" />
                                                            </DataItemTemplate>
                                                        </dx:CardViewHyperLinkColumn>
                                                    </Columns>

                                                    <CardLayoutProperties ColCount="1">
                                                        <Items>
                                                            <dx:CardViewColumnLayoutItem ColumnName="Ticket_ID" Visible="false" />
                                                            <dx:CardViewColumnLayoutItem ColumnName="Reply_ID" Visible="false" />
                                                            <dx:CardViewColumnLayoutItem ColumnName="CreatedBy" Caption="Reply By" />
                                                            <dx:CardViewColumnLayoutItem ColumnName="CreatedDate" Caption="Reply Date" />
                                                            <dx:CardViewColumnLayoutItem ColumnName="Reply" />
                                                            <dx:CardViewColumnLayoutItem ColumnName="UploadedFileID" Caption="File" />
                                                        </Items>
                                                    </CardLayoutProperties>

                                                    <SettingsPager EnableAdaptivity="true">
                                                        <SettingsTableLayout ColumnCount="1" />
                                                    </SettingsPager>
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

        <dx:TabPage Text="Ticket History">
            <ActiveTabStyle >
            </ActiveTabStyle>
            <ContentCollection>
                <dx:ContentControl ID="ContentControl4" runat="server">
                    <dx:ASPxFormLayout runat="server" ID="ASPxFormLayout5" CssClass="formLayout" Font-Size="X-Small">
                        <SettingsAdaptivity AdaptivityMode="SingleColumnWindowLimit" SwitchToSingleColumnAtWindowInnerWidth="700" />
                        <Items>
                            <dx:LayoutGroup Caption="Ticket History " ColCount="1" GroupBoxDecoration="HeadingLine" UseDefaultPaddings="false" Paddings-PaddingTop="10">
                                <Paddings PaddingTop="0px"></Paddings>
                                <GroupBoxStyle>
                                    <Caption Font-Bold="true" />
                                </GroupBoxStyle>
                                <Items>
                                    <dx:LayoutItem Caption="">
                                        <LayoutItemNestedControlCollection>
                                            <dx:LayoutItemNestedControlContainer>
                                                <dx:ASPxGridView ID="TicketHistory" runat="server" Theme="SoftOrange" Font-Size="X-Small">
                                                    <Settings HorizontalScrollBarMode="Visible" VerticalScrollBarMode="Visible" GridLines="Horizontal" />
                                                    <SettingsPopup>
                                                        <FilterControl AutoUpdatePosition="False"></FilterControl>
                                                    </SettingsPopup>
                                                    <Columns>
                                                        <dx:GridViewDataTextColumn FieldName="Audit_Id" Caption="Audit Id" Visible="false" />
                                                        <dx:GridViewDataTextColumn FieldName="Ticket_Id" Caption="Ticket Id" Visible="false" />
                                                        <dx:GridViewDataTextColumn FieldName="Ticket_NO" Caption="Ticket No" />
                                                        <dx:GridViewDataTextColumn FieldName="BTxt" Caption="Business Unit" />
                                                        <dx:GridViewDataTextColumn FieldName="DeptTxt" Caption="Department" />
                                                        <dx:GridViewDataTextColumn FieldName="CategoryName" Caption="Category" />
                                                        <dx:GridViewDataTextColumn FieldName="SubCategoryName" Caption="SubCategory" />
                                                        <dx:GridViewDataTextColumn FieldName="PriorityTxt" Caption="Priority" />
                                                        <dx:GridViewDataTextColumn FieldName="StateTxt" Caption="State" />
                                                        <dx:GridViewDataTextColumn FieldName="IssueTypeName" Caption="Issue Type" />
                                                        <dx:GridViewDataTextColumn FieldName="Subject" Caption="Subject" />
                                                        <dx:GridViewDataTextColumn FieldName="Description" Caption="Description" Visible="false" />
                                                        <dx:GridViewDataTextColumn FieldName="DescriptionText" Caption="Description" Visible="false" />
                                                        <dx:GridViewDataTextColumn FieldName="Notes" Caption="Notes" />
                                                        <dx:GridViewDataTextColumn FieldName="StartDate" Caption="Start Date">
                                                            <PropertiesTextEdit DisplayFormatString="dd/MM/yyyy hh:mm:ss tt" />
                                                        </dx:GridViewDataTextColumn>
                                                        <dx:GridViewDataTextColumn FieldName="DueDate" Caption="Due Date">
                                                            <PropertiesTextEdit DisplayFormatString="dd/MM/yyyy hh:mm:ss tt" />
                                                        </dx:GridViewDataTextColumn>
                                                        <dx:GridViewDataTextColumn FieldName="Requestedby" Caption="Requested By" />
                                                        <dx:GridViewDataTextColumn FieldName="Createdby" Caption="Created By" />
                                                        <dx:GridViewDataTextColumn FieldName="CreatedOn" Caption="Created Date" ReadOnly="true">
                                                            <PropertiesTextEdit DisplayFormatString="dd/MM/yyyy hh:mm:ss tt" />
                                                        </dx:GridViewDataTextColumn>
                                                        <dx:GridViewDataTextColumn FieldName="Modifyby" Caption="Modified By" />
                                                        <dx:GridViewDataTextColumn FieldName="ModifyOn" Caption="ModifyDate" ReadOnly="true">
                                                            <PropertiesTextEdit DisplayFormatString="dd/MM/yyyy hh:mm:ss tt" />
                                                        </dx:GridViewDataTextColumn>
                                                        <dx:GridViewDataTextColumn FieldName="Approvedby" Caption="Approved By" />
                                                        <dx:GridViewDataTextColumn FieldName="ApprovedOn" Caption="Approved On" ReadOnly="true">
                                                            <PropertiesTextEdit DisplayFormatString="dd/MM/yyyy hh:mm:ss tt" />
                                                        </dx:GridViewDataTextColumn>
                                                      <dx:GridViewDataCheckColumn FieldName="IsApproved" Caption="Is Approved"  />

                                                  <dx:GridViewDataTextColumn FieldName="Rejectedby" Caption="Rejected By" />
                                                        <dx:GridViewDataTextColumn FieldName="RejectedOn" Caption="Rejected On" ReadOnly="true">
                                                            <PropertiesTextEdit DisplayFormatString="dd/MM/yyyy hh:mm:ss tt" />
                                                        </dx:GridViewDataTextColumn>
                                                         <dx:GridViewDataTextColumn FieldName="Message" Caption="Response Message" />
                                                           <dx:GridViewDataTextColumn FieldName="ResolvedDate" Caption="Resolved Date" ReadOnly="true">
                                                            <PropertiesTextEdit DisplayFormatString="dd/MM/yyyy hh:mm:ss tt" />
                                                        </dx:GridViewDataTextColumn>
                                                        <dx:GridViewDataCheckColumn FieldName="IsDeleted" Caption="Is Deleted" Visible="false" />
                                                        <dx:GridViewDataTextColumn FieldName="ActionType" Caption="Action Type" />
                                                        <dx:GridViewDataTextColumn FieldName="AuditDate" Caption="Audit Date" ReadOnly="true">
                                                            <PropertiesTextEdit DisplayFormatString="dd/MM/yyyy hh:mm:ss tt" />
                                                        </dx:GridViewDataTextColumn>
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

        <dx:TabPage Text="Ticket Log">
            <ActiveTabStyle >
            </ActiveTabStyle>
            <ContentCollection>
                <dx:ContentControl ID="ContentControl6" runat="server">
                    <dx:ASPxFormLayout runat="server" ID="ASPxFormLayout13" CssClass="formLayout" Font-Size="X-Small">
                        <SettingsAdaptivity AdaptivityMode="SingleColumnWindowLimit" SwitchToSingleColumnAtWindowInnerWidth="700" />
                        <Items>
                            <dx:LayoutGroup Caption="Ticket Log " ColCount="1" GroupBoxDecoration="HeadingLine" UseDefaultPaddings="false" Paddings-PaddingTop="10">
                                <Paddings PaddingTop="0px"></Paddings>
                                <GroupBoxStyle>
                                    <Caption Font-Bold="true" />
                                </GroupBoxStyle>
                                <Items>
                                    <dx:LayoutItem Caption="">
                                        <LayoutItemNestedControlCollection>
                                            <dx:LayoutItemNestedControlContainer>
                                                <dx:ASPxGridView ID="TicketLogs" runat="server" Theme="SoftOrange" Font-Size="X-Small">
                                                    <Settings HorizontalScrollBarMode="Visible" VerticalScrollBarMode="Visible" GridLines="Horizontal" />
                                                    <SettingsPopup>
                                                        <FilterControl AutoUpdatePosition="False"></FilterControl>
                                                    </SettingsPopup>
                                                    <Columns>
                                                        
                                                        <dx:GridViewDataTextColumn FieldName="Date" Caption=" Date" ReadOnly="true" Width="300">
                                                            <PropertiesTextEdit DisplayFormatString="dd/MM/yyyy hh:mm:ss tt" />
                                                        </dx:GridViewDataTextColumn>
                                                        <dx:GridViewDataTextColumn FieldName="LastState" Caption="Last State "  Width="200"/>
                                                        <dx:GridViewDataTextColumn FieldName="CurrentState" Caption="Current State" Width="200"/>
                                                        <dx:GridViewDataTextColumn FieldName="PerformedBy" Caption="Performed By" Width="200"/>
                                                        <dx:GridViewDataTextColumn FieldName="Duration" Caption="Duration" Width="200"/>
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
        <dx:TabPage Text="Schedule Time">
            <ActiveTabStyle >
            </ActiveTabStyle>
            <ContentCollection>
                <dx:ContentControl ID="ContentControl5" runat="server">
                    <dx:ASPxFormLayout runat="server" ID="ASPxFormLayout8" CssClass="formLayout" Font-Size="X-Small">
                        <SettingsAdaptivity AdaptivityMode="SingleColumnWindowLimit" SwitchToSingleColumnAtWindowInnerWidth="700" />
                        <Items>
                            <dx:LayoutGroup Caption="Schedule Time" ColCount="3" GroupBoxDecoration="HeadingLine" UseDefaultPaddings="false" Paddings-PaddingTop="0">
                                <Paddings PaddingTop="10px"></Paddings>
                                <GroupBoxStyle>
                                    <Caption Font-Bold="true" />
                                </GroupBoxStyle>
                                <Items>
                                    <dx:LayoutItem Caption="Start Date">
                                        <LayoutItemNestedControlCollection>
                                            <dx:LayoutItemNestedControlContainer>
                                                <dx:ASPxDateEdit runat="server" ID="StartDateForLeadtime" DateOnError="Null" Font-Size="X-Small" EditFormat="Custom" EditFormatString="dd/MM/yyyy hh:mm:ss tt">
                                                    <TimeSectionProperties Visible="True" />
                                                    <ValidationSettings RequiredField-IsRequired="true" Display="Dynamic">
                                                        <RequiredField IsRequired="True"></RequiredField>
                                                    </ValidationSettings>
                                                </dx:ASPxDateEdit>
                                            </dx:LayoutItemNestedControlContainer>
                                        </LayoutItemNestedControlCollection>
                                    </dx:LayoutItem>
                                    <dx:LayoutItem Caption="End Date">
                                        <LayoutItemNestedControlCollection>
                                            <dx:LayoutItemNestedControlContainer>
                                                <dx:ASPxDateEdit runat="server" ID="EndDateForLeadtime" DateOnError="Null" Font-Size="X-Small" EditFormat="Custom" EditFormatString="dd/MM/yyyy hh:mm:ss tt">
                                                    <TimeSectionProperties Visible="True" />
                                                    <ValidationSettings RequiredField-IsRequired="true" Display="Dynamic">
                                                        <RequiredField IsRequired="True"></RequiredField>
                                                    </ValidationSettings>
                                                </dx:ASPxDateEdit>
                                            </dx:LayoutItemNestedControlContainer>
                                        </LayoutItemNestedControlCollection>
                                    </dx:LayoutItem>
                                    <dx:LayoutItem Caption="">
                                        <LayoutItemNestedControlCollection>
                                            <dx:LayoutItemNestedControlContainer>
                                                <dx:ASPxButton ID="bUpdateScheduleTime" runat="server" Font-Size="X-Small" Text="Update" Width="80" Theme="Default" OnClick="bUpdateScheduleTime_Click">
                                                    <Image IconID="dashboards_updatedataextract_svg_16x16">
                                                    </Image>
                                                </dx:ASPxButton>
                                            </dx:LayoutItemNestedControlContainer>
                                        </LayoutItemNestedControlCollection>
                                    </dx:LayoutItem>
                                </Items>
                            </dx:LayoutGroup>
                        </Items>
                    </dx:ASPxFormLayout>

                    <dx:ASPxFormLayout runat="server" ID="ASPxFormLayout9" CssClass="formLayout" Font-Size="X-Small">
                        <SettingsAdaptivity AdaptivityMode="SingleColumnWindowLimit" SwitchToSingleColumnAtWindowInnerWidth="700" />
                        <Items>
                            <dx:LayoutGroup Caption="Total time " ColCount="1" GroupBoxDecoration="None" UseDefaultPaddings="false" Paddings-PaddingTop="0">
                                <Paddings PaddingTop="0"></Paddings>
                                <GroupBoxStyle>
                                    <Caption Font-Bold="true" />
                                </GroupBoxStyle>
                                <Items>
                                    <dx:LayoutItem Caption="Total time">
                                        <LayoutItemNestedControlCollection>
                                            <dx:LayoutItemNestedControlContainer>
                                            </dx:LayoutItemNestedControlContainer>
                                        </LayoutItemNestedControlCollection>
                                    </dx:LayoutItem>
                                    <dx:LayoutItem Caption="Days">
                                        <LayoutItemNestedControlCollection>
                                            <dx:LayoutItemNestedControlContainer>
                                                <dx:ASPxLabel ID="LeadtimeDays" Text="Days" runat="server" Font-Size="X-Small" Font-Bold="true"></dx:ASPxLabel>
                                            </dx:LayoutItemNestedControlContainer>
                                        </LayoutItemNestedControlCollection>
                                    </dx:LayoutItem>
                                    <dx:LayoutItem Caption="Hours">
                                        <LayoutItemNestedControlCollection>
                                            <dx:LayoutItemNestedControlContainer>
                                                <dx:ASPxLabel ID="LeadtimeHours" Text="Hours" runat="server" Font-Size="X-Small" Font-Bold="true"></dx:ASPxLabel>
                                            </dx:LayoutItemNestedControlContainer>
                                        </LayoutItemNestedControlCollection>
                                    </dx:LayoutItem>
                                    <dx:LayoutItem Caption="Minutes">
                                        <LayoutItemNestedControlCollection>
                                            <dx:LayoutItemNestedControlContainer>
                                                <dx:ASPxLabel ID="LeadtimeMinutes" Text="Minutes" runat="server" Font-Size="X-Small" Font-Bold="true"></dx:ASPxLabel>
                                            </dx:LayoutItemNestedControlContainer>
                                        </LayoutItemNestedControlCollection>
                                    </dx:LayoutItem>
                                    <dx:LayoutItem Caption="Seconds">
                                        <LayoutItemNestedControlCollection>
                                            <dx:LayoutItemNestedControlContainer>
                                                <dx:ASPxLabel ID="LeadtimeSeconds" Text="Seconds" runat="server" Font-Size="X-Small" Font-Bold="true"></dx:ASPxLabel>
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
<dx:ASPxTextBox ID="TxtTicketID" runat="server" Width="170px" Visible="false" ReadOnly="true" Theme="Office365"></dx:ASPxTextBox>