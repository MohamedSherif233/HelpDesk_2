<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="ReqDetailsUC.ascx.cs" Inherits="HelpDesk_v1.UserControl.ReqDetailsUC" %>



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
<h4 style="margin:0% ; padding:0% ; background-color : gainsboro ">Request Details</h4>

<div style="background-color: gainsboro; width: 100%">
    <dx:ASPxButton ID="bUpdateRequestPopup" runat="server" Font-Size="X-Small" Text="Update" Width="80" Theme="Default" OnClick="bUpdateRequestPopup_Click">
       <Image IconID="dashboards_updatedataextract_svg_16x16">
       </Image>
   </dx:ASPxButton>

    <dx:ASPxButton ID="bRequestCompletePopup" runat="server" Text="Complete" Font-Size="X-Small" Width="80" Theme="Default" OnClick="bRequestCompletePopup_Click" CausesValidation="false">
        <Image IconID="outlookinspired_markcomplete_svg_16x16">
        </Image>
    </dx:ASPxButton>

    <dx:ASPxButton ID="bRequestCancelPopup" runat="server" Text="Cancel" Font-Size="X-Small" Width="80" Theme="Default" OnClick="bRequestCancelPopup_Click" CausesValidation="false">
        <Image IconID="outlookinspired_cancel_svg_16x16">
        </Image>
    </dx:ASPxButton>
        <dx:ASPxButton ID="bRequestApprovalPopup" runat="server" Text="Approval" Font-Size="X-Small" Width="80" Theme="Default" OnClick="bRequestApprovalPopup_Click">
        <Image IconID="businessobjects_bo_validation_svg_16x16">
        </Image>
    </dx:ASPxButton>
           <dx:ASPxButton ID="bRequestRejectPopup" runat="server" Text="Reject" Font-Size="X-Small" Width="80" Theme="Default" OnClick="bRequestRejectPopup_Click">
        <Image IconID="iconbuilder_actions_removecircled_svg_16x16">
        </Image>
    </dx:ASPxButton>
     <dx:ASPxButton ID="PrintRequest" runat="server" Text="Print" Font-Size="X-Small" Width="80" Theme="Default" OnClick="PrintRequest_Click" CausesValidation="false">
        <Image IconID="print_print_16x16" />
    </dx:ASPxButton>
    <dx:ASPxButton ID="RequestRatingPopup" runat="server" Text="Rating" Font-Size="X-Small" Width="80" Theme="Default" OnClick="bRequestRatingPopup_Click" CausesValidation="false">
        <Image IconID="iconbuilder_actions_rating_svg_16x16" />
    </dx:ASPxButton>
</div>
<hr style="background-color: orangered; color: orangered; height: 3px" />
<dx:ASPxLabel ID="MessageTxt" runat="server"
    CssClass="msg-box msg-info"
    Font-Size="Small"
    Font-Bold="true">
</dx:ASPxLabel>
<div style="display: flex; justify-content: flex-start; gap: 5px;">
    <dx:ASPxFormLayout runat="server" ID="FormLayout1" CssClass="formLayout" Font-Size="x-Small" Theme="Office365" BackColor="White" Width="80%" Font-Bold="true">
        <SettingsAdaptivity AdaptivityMode="SingleColumnWindowLimit" SwitchToSingleColumnAtWindowInnerWidth="700" />
        <Items>
            <dx:LayoutGroup Caption="New Request" ColCount="2" GroupBoxDecoration="None" UseDefaultPaddings="false" Paddings-PaddingTop="0">
                <Paddings PaddingTop="0px"></Paddings>
                <GroupBoxStyle>
                    <Caption Font-Bold="true" Font-Size="x-Small" />
                </GroupBoxStyle>
                <Items>
                      <dx:LayoutItem Caption="Requested By :" Paddings-PaddingTop="0px">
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
                    <dx:LayoutItem Caption="Request Type" Paddings-PaddingTop="0px">
                        <LayoutItemNestedControlCollection>
                            <dx:LayoutItemNestedControlContainer>
                                <dx:ASPxComboBox ID="RequestTypeLst" runat="server" Font-Size="x-Small">
                                    <ValidationSettings RequiredField-IsRequired="true" Display="Dynamic">
                                        <RequiredField IsRequired="True"></RequiredField>
                                    </ValidationSettings>
                                </dx:ASPxComboBox>
                            </dx:LayoutItemNestedControlContainer>
                        </LayoutItemNestedControlCollection>
                    </dx:LayoutItem>
                    <dx:LayoutItem Caption="priority" Paddings-PaddingTop="0px">
                        <LayoutItemNestedControlCollection>
                            <dx:LayoutItemNestedControlContainer>
                                <dx:ASPxComboBox ID="PriorityLst" runat="server" Font-Size="x-Small">
                                    <ValidationSettings RequiredField-IsRequired="true" Display="Dynamic">
                                        <RequiredField IsRequired="True"></RequiredField>
                                    </ValidationSettings>
                                </dx:ASPxComboBox>
                            </dx:LayoutItemNestedControlContainer>
                        </LayoutItemNestedControlCollection>
                    </dx:LayoutItem>
                    <dx:LayoutItem Caption="Title" Width="100%">
                        <LayoutItemNestedControlCollection>
                            <dx:LayoutItemNestedControlContainer>
                                <dx:ASPxTextBox runat="server" ID="RequestTitleTxt" Height="2pc" Font-Size="x-Small">
                                    <ValidationSettings RequiredField-IsRequired="true" Display="Dynamic">
                                        <RequiredField IsRequired="True"></RequiredField>
                                    </ValidationSettings>
                                </dx:ASPxTextBox>
                            </dx:LayoutItemNestedControlContainer>
                        </LayoutItemNestedControlCollection>
                    </dx:LayoutItem>
                    <dx:LayoutItem Caption="Description" Width="100%">
                        <LayoutItemNestedControlCollection>
                            <dx:LayoutItemNestedControlContainer>
                                <dx:ASPxMemo ID="DescriptionTxt" runat="server" Rows="15" Font-Size="x-Small">
                                </dx:ASPxMemo>
                            </dx:LayoutItemNestedControlContainer>
                        </LayoutItemNestedControlCollection>
                    </dx:LayoutItem>
                    <dx:LayoutItem Caption="Notes :" Width="100%">
                        <LayoutItemNestedControlCollection>
                            <dx:LayoutItemNestedControlContainer>
                                <dx:ASPxMemo ID="NotesTxt" runat="server" Rows="5" Font-Size="x-Small">
                                </dx:ASPxMemo>
                            </dx:LayoutItemNestedControlContainer>
                        </LayoutItemNestedControlCollection>
                    </dx:LayoutItem>

                          <dx:LayoutItem Caption="Assign">
                                            <LayoutItemNestedControlCollection>
                                                <dx:LayoutItemNestedControlContainer>
                                                    <dx:ASPxComboBox ID="AssignComboBoxLst" runat="server" EnableMultiSelect="False" DropDownStyle="DropDown" Font-Size="X-Small">
                                                    </dx:ASPxComboBox>

                                                    <dx:ASPxButton ID="bAssignButton" runat="server" Text="Assign" Width="100" Theme="Default" OnClick="AssignButton_Click" CausesValidation="false">
                                                        <Image IconID="people_assignto_16x16">
                                                        </Image>
                                                    </dx:ASPxButton>
                                                    <dx:ASPxLabel ID="AssignchecK" runat="server" Text="" Font-Size="1pc"></dx:ASPxLabel>
                                               
                                                  
                                                </dx:LayoutItemNestedControlContainer>
                                            </LayoutItemNestedControlCollection>
                        </dx:LayoutItem>


                                <dx:LayoutItem Caption="Involved Parties">
                                            <LayoutItemNestedControlCollection>
                                                <dx:LayoutItemNestedControlContainer>
<%--                                                     <dx:ASPxTokenBox ID="InvolvedPartiesLst" runat="server" IncrementalFilteringMode="Contains" Theme="Default"  Width="100%" >
                                                     </dx:ASPxTokenBox>--%>
                                                    
                                                    <dx:ASPxTokenBox 
    ID="InvolvedPartiesLst" 
    runat="server" 
    IncrementalFilteringMode="Contains" 
    Width="100%" 
    Theme="Default"
    AutoPostBack="true"
    OnValueChanged="InvolvedPartiesLst_ValueChanged">
</dx:ASPxTokenBox>
                                                 <dx:ASPxButton ID="btnSave" runat="server" Text="Update Involved Parties" Theme="Default" OnClick="btnSave_Click">
                                                          <Image IconID="people_assignto_16x16">
                                                        </Image>
                                                 </dx:ASPxButton>
                                                <dx:ASPxLabel ID="InvolvedPartieschecK" runat="server" Text="" Font-Size="1pc"></dx:ASPxLabel>
                                                </dx:LayoutItemNestedControlContainer>
                                            </LayoutItemNestedControlCollection>
                               </dx:LayoutItem>

                    <dx:LayoutItem Caption="" Width="100%">
                        <LayoutItemNestedControlCollection>
                            <dx:LayoutItemNestedControlContainer>
                                <dx:ASPxLabel ID="ErrorLabel" runat="server" Text="" ForeColor="Red" Font-Size="1pc"></dx:ASPxLabel>
                                <dx:ASPxLabel ID="SuccessLabel" runat="server" Text="" ForeColor="green" Font-Size="1pc"></dx:ASPxLabel>
                                <asp:FileUpload ID="FileUpload" runat="server" AllowMultiple="true" Theme="Default"/>
                                <dx:ASPxButton ID="bUpload" runat="server" Text="Attach" OnClick="bUpload_Click" Theme="Default">
                                    <Image IconID="mail_attachment_16x16">
                                    </Image>
                                </dx:ASPxButton>
                            </dx:LayoutItemNestedControlContainer>
                        </LayoutItemNestedControlCollection>
                    </dx:LayoutItem>
                    <dx:LayoutItem Caption="Attachments" Width="100%">
                        <LayoutItemNestedControlCollection>
                            <dx:LayoutItemNestedControlContainer>
                      <dx:ASPxGridView ID="GridViewFiles" runat="server" Theme="SoftOrange" Font-Size="X-Small" AutoGenerateColumns="False" KeyFieldName="UploadedFileID">
                                    <ClientSideEvents RowDblClick="onRowDblClick" />
                                    <Columns>
                                        <dx:GridViewDataTextColumn FieldName="UploadedFileID" Caption="UploadedFileID" Visible="false" />
                                        <dx:GridViewDataTextColumn FieldName="FileName" Caption="File Name" />
                                        <dx:GridViewDataTextColumn FieldName="HashFileName" Caption="Hash File Name" />
                                        <dx:GridViewDataTextColumn FieldName="Extension" Caption="Extension" />
                                        <dx:GridViewDataTextColumn FieldName="CreatedDate" Caption="Created On" >
                                        <PropertiesTextEdit DisplayFormatString="dd/MM/yyyy hh:mm:ss tt" />
                                        </dx:GridViewDataTextColumn>
                                    </Columns>
                                </dx:ASPxGridView>
                            </dx:LayoutItemNestedControlContainer>
                        </LayoutItemNestedControlCollection>
                    </dx:LayoutItem>
                    <dx:LayoutItem Caption="" Width="100%" Paddings-PaddingTop="20px">
                        <LayoutItemNestedControlCollection>
                            <dx:LayoutItemNestedControlContainer>
                            </dx:LayoutItemNestedControlContainer>
                        </LayoutItemNestedControlCollection>
                    </dx:LayoutItem>
                </Items>
            </dx:LayoutGroup>
        </Items>
    </dx:ASPxFormLayout>
    <div style="justify-content: flex-start; gap: 15px;">
        <dx:ASPxFormLayout runat="server" ID="ASPxFormLayout1" Font-Size="x-Small" Font-Bold="true" Theme="RedWine" Width="350">
            <SettingsAdaptivity AdaptivityMode="SingleColumnWindowLimit" SwitchToSingleColumnAtWindowInnerWidth="500" />
            <Items>
                <dx:LayoutGroup Caption="Request" ColCount="1" GroupBoxDecoration="HeadingLine" UseDefaultPaddings="false" Paddings-PaddingTop="10">
                    <Paddings PaddingTop="0px"></Paddings>
                    <GroupBoxStyle>
                        <Caption Font-Bold="true" />
                    </GroupBoxStyle>
                    <Items>
                        <dx:LayoutItem Caption="Request NO">
                            <LayoutItemNestedControlCollection>
                                <dx:LayoutItemNestedControlContainer>
                                    <dx:ASPxTextBox ID="RequestNOTxt" runat="server" Font-Size="x-Small" ReadOnly="true" Border-BorderStyle="None" Font-Bold="true">
                                    </dx:ASPxTextBox>
                                </dx:LayoutItemNestedControlContainer>
                            </LayoutItemNestedControlCollection>
                        </dx:LayoutItem>
                        <dx:LayoutItem Caption="State">
                            <LayoutItemNestedControlCollection>
                                <dx:LayoutItemNestedControlContainer>
                                    <dx:ASPxComboBox ID="StateLst" runat="server" Font-Size="x-Small" Font-Bold="true">
                                    </dx:ASPxComboBox>
                                </dx:LayoutItemNestedControlContainer>
                            </LayoutItemNestedControlCollection>
                        </dx:LayoutItem>
                        <dx:LayoutItem Caption="Created By">
                            <LayoutItemNestedControlCollection>
                                <dx:LayoutItemNestedControlContainer>
                                    <dx:ASPxTextBox ID="CreatedbyTxt" runat="server" Font-Size="x-Small" ReadOnly="true" Border-BorderStyle="None" Font-Bold="true">
                                    </dx:ASPxTextBox>
                                </dx:LayoutItemNestedControlContainer>
                            </LayoutItemNestedControlCollection>
                        </dx:LayoutItem>
                        <dx:LayoutItem Caption="Created On">
                            <LayoutItemNestedControlCollection>
                                <dx:LayoutItemNestedControlContainer>
                                    <dx:ASPxTextBox ID="CreatedOnTxt" runat="server" Font-Size="x-Small" ReadOnly="true" Border-BorderStyle="None" Font-Bold="true">
                                    </dx:ASPxTextBox>
                                </dx:LayoutItemNestedControlContainer>
                            </LayoutItemNestedControlCollection>
                        </dx:LayoutItem>
                        <dx:LayoutItem Caption="Modify By">
                            <LayoutItemNestedControlCollection>
                                <dx:LayoutItemNestedControlContainer>
                                    <dx:ASPxTextBox ID="ModifyByTxt" runat="server" Font-Size="x-Small" ReadOnly="true" Border-BorderStyle="None" Font-Bold="true">
                                    </dx:ASPxTextBox>
                                </dx:LayoutItemNestedControlContainer>
                            </LayoutItemNestedControlCollection>
                        </dx:LayoutItem>
                        <dx:LayoutItem Caption="Modify On">
                            <LayoutItemNestedControlCollection>
                                <dx:LayoutItemNestedControlContainer>
                                    <dx:ASPxTextBox ID="ModifyOnTxt" runat="server" Font-Size="x-Small" ReadOnly="true" Border-BorderStyle="None" Font-Bold="true">
                                    </dx:ASPxTextBox>
                                </dx:LayoutItemNestedControlContainer>
                            </LayoutItemNestedControlCollection>
                        </dx:LayoutItem>
                                              <dx:LayoutItem Caption="Approved By">
                            <LayoutItemNestedControlCollection>
                                <dx:LayoutItemNestedControlContainer>
                                    <dx:ASPxTextBox ID="ApprovedbyTxt" runat="server" Font-Size="x-Small" ReadOnly="true" Border-BorderStyle="None" Font-Bold="true">
                                    </dx:ASPxTextBox>
                                </dx:LayoutItemNestedControlContainer>
                            </LayoutItemNestedControlCollection>
                        </dx:LayoutItem>
                        <dx:LayoutItem Caption="Approved On">
                            <LayoutItemNestedControlCollection>
                                <dx:LayoutItemNestedControlContainer>
                                    <dx:ASPxTextBox ID="ApprovedOnTxt" runat="server" Font-Size="x-Small" ReadOnly="true" Border-BorderStyle="None" Font-Bold="true">
                                    </dx:ASPxTextBox>
                                </dx:LayoutItemNestedControlContainer>
                            </LayoutItemNestedControlCollection>
                        </dx:LayoutItem>

                                  <dx:LayoutItem Caption="Rejected By">
                            <LayoutItemNestedControlCollection>
                                <dx:LayoutItemNestedControlContainer>
                                    <dx:ASPxTextBox ID="RejectedbyTxt" runat="server" Font-Size="x-Small" ReadOnly="true" Border-BorderStyle="None" Font-Bold="true">
                                    </dx:ASPxTextBox>
                                </dx:LayoutItemNestedControlContainer>
                            </LayoutItemNestedControlCollection>
                        </dx:LayoutItem>
                        <dx:LayoutItem Caption="Rejected On">
                            <LayoutItemNestedControlCollection>
                                <dx:LayoutItemNestedControlContainer>
                                    <dx:ASPxTextBox ID="RejectedOnTxt" runat="server" Font-Size="x-Small" ReadOnly="true" Border-BorderStyle="None" Font-Bold="true">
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
                                    <dx:LayoutGroup Caption="Assign Request " ColCount="1" GroupBoxDecoration="HeadingLine" UseDefaultPaddings="false">
                                        <Paddings PaddingTop="0px"></Paddings>
                                        <GroupBoxStyle>
                                            <Caption Font-Bold="true" />
                                        </GroupBoxStyle>
                                        <Items>

                                            <dx:LayoutItem Caption="Assign To">
                                                <LayoutItemNestedControlCollection>
                                                    <dx:LayoutItemNestedControlContainer>
                                                        <dx:ASPxListBox ID="AssignToListBox" runat="server" Font-Bold="true" Height="60px" EnableScrolling="True" Font-Size="X-Small" ></dx:ASPxListBox>
                                                    </dx:LayoutItemNestedControlContainer>
                                                </LayoutItemNestedControlCollection>
                                            </dx:LayoutItem>
                                        </Items>
                                    </dx:LayoutGroup>
                                </Items>
                            </dx:ASPxFormLayout>
        <dx:ASPxFormLayout runat="server" ID="ASPxFormLayout2" Font-Size="x-Small" Font-Bold="true" Theme="RedWine" Width="350">
            <SettingsAdaptivity AdaptivityMode="SingleColumnWindowLimit" SwitchToSingleColumnAtWindowInnerWidth="500" />
            <Items>

                <dx:LayoutGroup Caption="Request Rating" ColCount="1" GroupBoxDecoration="HeadingLine" UseDefaultPaddings="false" Paddings-PaddingTop="10">
                    <Paddings PaddingTop="0px"></Paddings>
                    <GroupBoxStyle>
                        <Caption Font-Bold="true" />
                    </GroupBoxStyle>
                    <Items>
                        <dx:LayoutItem Caption="">
                            <LayoutItemNestedControlCollection>
                                <dx:LayoutItemNestedControlContainer>
                                    <dx:ASPxRatingControl ID="RequestRatingView" runat="server" ReadOnly="true" BackColor="White" Theme="Default">
                                    </dx:ASPxRatingControl>
                                </dx:LayoutItemNestedControlContainer>
                            </LayoutItemNestedControlCollection>
                        </dx:LayoutItem>
                    </Items>
                </dx:LayoutGroup>
            </Items>
        </dx:ASPxFormLayout>
    </div>
</div>

<dx:ASPxFormLayout runat="server" ID="ASPxFormLayout3" Font-Size="x-Small" Font-Bold="true" Width="100%">

    <SettingsAdaptivity AdaptivityMode="SingleColumnWindowLimit" SwitchToSingleColumnAtWindowInnerWidth="500" />
    <Items>
        <dx:LayoutGroup Caption="Request Details" ColCount="1" GroupBoxDecoration="Default" UseDefaultPaddings="false" Paddings-PaddingTop="10">
            <Paddings PaddingTop="0px"></Paddings>
            <GroupBoxStyle>
                <Caption Font-Bold="true" />
            </GroupBoxStyle>
            <Items>
                <dx:LayoutItem Caption="">
                    <LayoutItemNestedControlCollection>
                        <dx:LayoutItemNestedControlContainer>
                            <dx:ASPxGridView ID="GridRequestDetails"  runat="server" EnableRowsCache="false" Width="100%"
                                Theme="SoftOrange" Font-Size="x-Small" OnRowInserting="GridRequestDetails_RowInserting"
                                OnRowUpdating="GridRequestDetails_RowUpdating"
                                OnRowDeleting="GridRequestDetails_RowDeleting" KeyFieldName="RequestDetail_ID">
                                <Columns>
                                    <dx:GridViewCommandColumn ShowNewButtonInHeader="true" ShowDeleteButton="true" ShowCancelButton="true" Width="150" />
                                    <dx:GridViewDataTextColumn FieldName="Description" Caption="Description" Width="500">
                                    </dx:GridViewDataTextColumn>
                                    <dx:GridViewDataTextColumn FieldName="Note" Caption="Note" Width="100">
                                    </dx:GridViewDataTextColumn>
                                    <dx:GridViewDataTextColumn FieldName="Createdby" Caption="Createdby" />
                                    <dx:GridViewDataTextColumn FieldName="CreatedOn" Caption="Created On" Width="100" ReadOnly="true">
                                        <PropertiesTextEdit DisplayFormatString="dd/MM/yyyy hh:mm:ss tt" />
                                    </dx:GridViewDataTextColumn>
                                    <dx:GridViewDataTextColumn FieldName="Modifyby" Caption="Modifyby" />
                                    <dx:GridViewDataTextColumn FieldName="ModifyOn" Caption="Modify On" Width="100" ReadOnly="true">
                                        <PropertiesTextEdit DisplayFormatString="dd/MM/yyyy hh:mm:ss tt" />
                                    </dx:GridViewDataTextColumn>
                                    <dx:GridViewDataTextColumn FieldName="StateTxt" Caption="State" Width="100">
                                    </dx:GridViewDataTextColumn>
                                    <dx:GridViewDataCheckColumn Width="20" Caption="IsDone" FieldName="IsDone">
                                    </dx:GridViewDataCheckColumn>
                                </Columns>
                                <Settings VerticalScrollableHeight="594" />
                                <SettingsEditing Mode="Batch" />
                            </dx:ASPxGridView>
                        </dx:LayoutItemNestedControlContainer>
                    </LayoutItemNestedControlCollection>
                </dx:LayoutItem>
            </Items>
        </dx:LayoutGroup>
    </Items>
</dx:ASPxFormLayout>

<dx:ASPxPopupControl ID="PopupControl5" runat="server" ShowOnPageLoad="false" ClientInstanceName="modal1" HeaderText="Confirmation Message" CloseOnEscape="false" CloseAction="CloseButton" ShowFooter="true" Font-Size="Small">
    <ContentStyle Paddings-Padding="0" Paddings-PaddingTop="12">
        <Paddings Padding="0px" PaddingTop="12px" PaddingLeft="20%" PaddingBottom="12px"></Paddings>
    </ContentStyle>
    <SettingsAdaptivity Mode="Always" VerticalAlign="WindowCenter" MaxWidth="30%" />
    <ContentCollection>
        <dx:PopupControlContentControl>
            <dx:ASPxLabel ID="ASPxLabel4" runat="server" Font-Size="Small" Font-Bold="true"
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
                                        <dx:ASPxButton ID="bUpdateRequestCancelPopup" runat="server" CssClass="cancelButton" Text="Close" AutoPostBack="false" Width="80"
                                            Theme="Default" Font-Size="X-Small" OnClick="bUpdateRequestCancelPopup_Click">
                                            <ClientSideEvents Click="function(s, e) { modal1.Hide(); }" />
                                            <Image IconID="actions_cancel_16x16"></Image>
                                        </dx:ASPxButton>
                                        <dx:ASPxButton ID="bUpdateRequest" runat="server" Font-Size="X-Small" Text="Update" Width="80" Theme="Default" OnClick="bUpdateRequest_Click">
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
<dx:ASPxPopupControl ID="PopupControl1" runat="server" ShowOnPageLoad="false" ClientInstanceName="modal1" HeaderText="Confirmation Message" CloseOnEscape="false" CloseAction="CloseButton" ShowFooter="true" Font-Size="Small">
    <ContentStyle Paddings-Padding="0" Paddings-PaddingTop="12">
        <Paddings Padding="0px" PaddingTop="12px" PaddingLeft="20%" PaddingBottom="12px"></Paddings>
    </ContentStyle>
    <SettingsAdaptivity Mode="Always" VerticalAlign="WindowCenter" MaxWidth="30%" />
    <ContentCollection>
        <dx:PopupControlContentControl>
            <dx:ASPxLabel ID="ASPxLabel1" runat="server" Font-Size="Small" Font-Bold="true"
                Text="Are you sure you want to cancel the Request ? " Border-BorderStyle="None">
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
                                        <dx:ASPxButton ID="bRequestCanceledCancelPopup" runat="server" CssClass="cancelButton" Text="Close" AutoPostBack="false" Width="80" Theme="Default" Font-Size="X-Small" OnClick="bRequestCanceledCancelPopup_Click">
                                            <ClientSideEvents Click="function(s, e) { modal1.Hide(); }" />
                                            <Image IconID="actions_cancel_16x16"></Image>
                                        </dx:ASPxButton>
                                        <dx:ASPxButton ID="bRequestcancel" runat="server" Text="Cancel Request" Font-Size="X-Small" Width="80" Theme="Default" OnClick="bRequestcancel_Click">
                                            <Image IconID="outlookinspired_cancel_svg_16x16">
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
<dx:ASPxPopupControl ID="PopupControl2" runat="server" ShowOnPageLoad="false" ClientInstanceName="modal1" HeaderText="Confirmation Message" CloseOnEscape="false" CloseAction="CloseButton" ShowFooter="true" Font-Size="Small">
    <ContentStyle Paddings-Padding="0" Paddings-PaddingTop="12">
        <Paddings Padding="0px" PaddingTop="12px" PaddingLeft="20%" PaddingBottom="12px"></Paddings>
    </ContentStyle>
    <SettingsAdaptivity Mode="Always" VerticalAlign="WindowCenter" MaxWidth="30%" />
    <ContentCollection>
        <dx:PopupControlContentControl>
            <dx:ASPxLabel ID="ASPxLabel2" runat="server" Font-Size="Small" Font-Bold="true"
                Text="Are you sure you want to Complete the Request ? " Border-BorderStyle="None">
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
                                        <dx:ASPxButton ID="bRequestCompleteCancelPopup" runat="server" CssClass="cancelButton" Text="Close" AutoPostBack="false" Width="80" Theme="Default" Font-Size="X-Small" OnClick="bRequestCompleteCancelPopup_Click">
                                            <ClientSideEvents Click="function(s, e) { modal1.Hide(); }" />
                                            <Image IconID="actions_cancel_16x16"></Image>
                                        </dx:ASPxButton>
                                        <dx:ASPxButton ID="bRequestComplete" runat="server" Text="Complete" Font-Size="X-Small" Width="80" Theme="Default" OnClick="bRequestComplete_Click">
                                            <Image IconID="outlookinspired_markcomplete_svg_16x16"></Image>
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
<dx:ASPxPopupControl ID="PopupControl3" runat="server" ShowOnPageLoad="false" ClientInstanceName="modal1" HeaderText="Request Rating" CloseOnEscape="false" CloseAction="CloseButton" ShowFooter="true" Font-Size="Small">
    <ContentStyle Paddings-Padding="0" Paddings-PaddingTop="12">
        <Paddings Padding="0px" PaddingTop="0px" PaddingLeft="18%" PaddingBottom="0px"></Paddings>
    </ContentStyle>
    <SettingsAdaptivity Mode="Always" VerticalAlign="WindowCenter" MaxWidth="15%" />
    <ContentCollection>
        <dx:PopupControlContentControl>
            <dx:ASPxRatingControl ID="RequestRating" runat="server" Theme="Default">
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
                                        <dx:ASPxButton ID="bRequestRatingCancelPopup" runat="server" CssClass="cancelButton" Text="Close" AutoPostBack="false" Width="80"
                                            Theme="Default" Font-Size="X-Small" OnClick="bRequestRatingCancelPopup_Click">
                                            <ClientSideEvents Click="function(s, e) { modal1.Hide(); }" />
                                            <Image IconID="actions_cancel_16x16"></Image>
                                        </dx:ASPxButton>
                                        <dx:ASPxButton ID="bRequestRating" runat="server" Font-Size="X-Small" Text="OK" Width="80" Theme="Default" OnClick="bRequestRating_Click">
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

<dx:ASPxPopupControl ID="PopupControl" runat="server" ShowOnPageLoad="false" ClientInstanceName="modal1" HeaderText="Confirmation Message" CloseOnEscape="false" CloseAction="CloseButton" ShowFooter="true" Font-Size="Small">
    <ContentStyle Paddings-Padding="0" Paddings-PaddingTop="12">
        <Paddings Padding="0px" PaddingTop="12px" PaddingLeft="20%" PaddingBottom="12px"></Paddings>
    </ContentStyle>
    <SettingsAdaptivity Mode="Always" VerticalAlign="WindowCenter" MaxWidth="30%" />
    <ContentCollection>
        <dx:PopupControlContentControl>
            <dx:ASPxLabel ID="txtConfirmationmessage" runat="server" Font-Size="Small" Font-Bold="true"
                Text="Do you want to approve this Request ? " Border-BorderStyle="None">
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
                                        <dx:ASPxButton ID="bRequestApprovalCancelPopup" runat="server" CssClass="cancelButton" Text="Close" AutoPostBack="false" Width="80" Theme="Default" Font-Size="X-Small" OnClick="bRequestApprovalCancelPopup_Click">
                                            <ClientSideEvents Click="function(s, e) { modal1.Hide(); }" />
                                            <Image IconID="actions_cancel_16x16"></Image>
                                        </dx:ASPxButton>
                                        <dx:ASPxButton ID="bRequestApproval" runat="server" Text="Approval" Font-Size="X-Small" Width="80" Theme="Default" OnClick="bRequestApproval_Click">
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
<dx:ASPxPopupControl ID="PopupControl6" runat="server" ShowOnPageLoad="false" ClientInstanceName="modal1" HeaderText="Confirmation Message" CloseOnEscape="false" CloseAction="CloseButton" ShowFooter="true" Font-Size="Small">
    <ContentStyle Paddings-Padding="0" Paddings-PaddingTop="12">
        <Paddings Padding="0px" PaddingTop="12px" PaddingLeft="20%" PaddingBottom="12px"></Paddings>
    </ContentStyle>
    <SettingsAdaptivity Mode="Always" VerticalAlign="WindowCenter" MaxWidth="30%" />
    <ContentCollection>
        <dx:PopupControlContentControl>
            <dx:ASPxLabel ID="ASPxLabel3" runat="server" Font-Size="Small" Font-Bold="true"
                Text="Are you sure you want to Reject the Request ? " Border-BorderStyle="None">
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
                                        <dx:ASPxButton ID="bRejectRequestCancelPopup" runat="server" CssClass="cancelButton" Text="Close" AutoPostBack="false" Width="80"
                                           Theme="Default" Font-Size="X-Small" OnClick="bRejectRequestCancelPopup_Click">
                                            <ClientSideEvents Click="function(s, e) { modal1.Hide(); }" />
                                            <Image IconID="actions_cancel_16x16"></Image>
                                        </dx:ASPxButton>
                                        <dx:ASPxButton ID="bRejectRequest" runat="server" Font-Size="X-Small" Text="Reject" Width="80" Theme="Default" OnClick="bRejectRequest_Click">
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

<dx:ASPxTextBox ID="TxtRequestID" runat="server" Width="170px" ReadOnly="true" Visible="false"></dx:ASPxTextBox>