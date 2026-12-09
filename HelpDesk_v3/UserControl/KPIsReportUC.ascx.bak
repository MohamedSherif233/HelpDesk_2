<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="KPIsReportUC.ascx.cs" Inherits="HelpDesk_v1.UserControl.KPIsReportUC" %>
<%@ Register Assembly="DevExpress.Web.ASPxPivotGrid.v21.1, Version=21.1.3.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web.ASPxPivotGrid" TagPrefix="dx" %>

<script src="../Content/js/sweetalert/JavaScript.js"></script>


<h4 style="margin:0% ; padding:0% ; background-color : gainsboro ">KPIs Report</h4>


<dx:ASPxGridView ID="gridViewT" runat="server"  AutoGenerateColumns="False" KeyFieldName="Year"
    Width="100%" Theme="SoftOrange"  Font-Size="X-Small">
        <Settings HorizontalScrollBarMode="Visible" VerticalScrollBarMode="Visible" VerticalScrollableHeight="400" />

    <SettingsBehavior AutoExpandAllGroups="false" />
    <Settings ShowFilterRow="false" ShowGroupPanel="True" ShowHeaderFilterButton="True" />
    <SettingsPager Mode="ShowPager"   />
    <Settings ShowFooter="True"  />
    <SettingsPopup>
        <FilterControl AutoUpdatePosition="true"></FilterControl>
        
    </SettingsPopup>

<SettingsPager PageSize="10" Mode="ShowPager"  />
    <SettingsSearchPanel Visible="True" />
    <Toolbars>
        <dx:GridViewToolbar>
            <SettingsAdaptivity Enabled="true" EnableCollapseRootItemsToIcons="true" />
            <Items>
                <dx:GridViewToolbarItem Command="ExportToXls" />
                <dx:GridViewToolbarItem Command="Refresh" />
                <dx:GridViewToolbarItem Command="ClearFilter" />
                <dx:GridViewToolbarItem Command="ClearGrouping" />
                <dx:GridViewToolbarItem Command="ShowCustomizationDialog" />
            </Items>
        </dx:GridViewToolbar>
    </Toolbars>
           <Settings ShowFooter="true" />
               <Settings ShowGroupFooter="VisibleIfExpanded" />
    <Columns >
        <dx:GridViewDataTextColumn FieldName="Year" Caption="Year" ReadOnly="True" SortOrder="Descending" GroupIndex="0" />
     <dx:GridViewBandColumn Caption="Q1" >
    <Columns>
        <dx:GridViewDataTextColumn FieldName="Q1_KPI_Name" Caption="KPI" />
        <dx:GridViewDataTextColumn FieldName="Q1_Target" Caption="KPI Target" PropertiesTextEdit-DisplayFormatString="{0} %" />
        <dx:GridViewDataTextColumn FieldName="Q1_Weight" Caption="KPI Weight" PropertiesTextEdit-DisplayFormatString="{0} %" />
        <dx:GridViewDataMemoColumn FieldName="Q1_Formulas" Caption="Formulas" />
        <dx:GridViewDataTextColumn FieldName="Q1_Results" Caption="Results" PropertiesTextEdit-DisplayFormatString="{0} %" />
        <dx:GridViewDataTextColumn FieldName="Q1_Achieved" Caption="Achieved" PropertiesTextEdit-DisplayFormatString="{0} %" />
        <dx:GridViewDataTextColumn FieldName="Q1_KPIDepartmentPercentage" Caption="KPI Dept Percentage %" PropertiesTextEdit-DisplayFormatString="{0} %" />
    </Columns>
</dx:GridViewBandColumn>

        
    <dx:GridViewBandColumn Caption="Q2">
    <Columns>
        <dx:GridViewDataTextColumn FieldName="Q2_KPI_Name" Caption="KPI" />
        <dx:GridViewDataTextColumn FieldName="Q2_Target" Caption="KPI Target" PropertiesTextEdit-DisplayFormatString="{0} %" />
        <dx:GridViewDataTextColumn FieldName="Q2_Weight" Caption="KPI Weight" PropertiesTextEdit-DisplayFormatString="{0} %" />
        <dx:GridViewDataMemoColumn FieldName="Q2_Formulas" Caption="Formulas" />
        <dx:GridViewDataTextColumn FieldName="Q2_Results" Caption="Results" PropertiesTextEdit-DisplayFormatString="{0} %" />
        <dx:GridViewDataTextColumn FieldName="Q2_Achieved" Caption="Achieved" PropertiesTextEdit-DisplayFormatString="{0} %" />
        <dx:GridViewDataTextColumn FieldName="Q2_KPIDepartmentPercentage" Caption="KPI Dept Percentage %" PropertiesTextEdit-DisplayFormatString="{0} %" />
    </Columns>
</dx:GridViewBandColumn>

        
 <dx:GridViewBandColumn Caption="Q3">
    <Columns>
        <dx:GridViewDataTextColumn FieldName="Q3_KPI_Name" Caption="KPI" />
        <dx:GridViewDataTextColumn FieldName="Q3_Target" Caption="KPI Target" PropertiesTextEdit-DisplayFormatString="{0} %" />
        <dx:GridViewDataTextColumn FieldName="Q3_Weight" Caption="KPI Weight" PropertiesTextEdit-DisplayFormatString="{0} %" />
        <dx:GridViewDataMemoColumn FieldName="Q3_Formulas" Caption="Formulas" />
        <dx:GridViewDataTextColumn FieldName="Q3_Results" Caption="Results" PropertiesTextEdit-DisplayFormatString="{0} %" />
        <dx:GridViewDataTextColumn FieldName="Q3_Achieved" Caption="Achieved" PropertiesTextEdit-DisplayFormatString="{0} %" />
        <dx:GridViewDataTextColumn FieldName="Q3_KPIDepartmentPercentage" Caption="KPI Dept Percentage %" PropertiesTextEdit-DisplayFormatString="{0} %" />
    </Columns>
</dx:GridViewBandColumn>

       <dx:GridViewBandColumn Caption="Q4">
    <Columns>
        <dx:GridViewDataTextColumn FieldName="Q4_KPI_Name" Caption="KPI" />
        <dx:GridViewDataTextColumn FieldName="Q4_Target" Caption="KPI Target" PropertiesTextEdit-DisplayFormatString="{0} %" />
        <dx:GridViewDataTextColumn FieldName="Q4_Weight" Caption="KPI Weight" PropertiesTextEdit-DisplayFormatString="{0} %" />
        <dx:GridViewDataMemoColumn FieldName="Q4_Formulas" Caption="Formulas" />
        <dx:GridViewDataTextColumn FieldName="Q4_Results" Caption="Results" PropertiesTextEdit-DisplayFormatString="{0} %" />
        <dx:GridViewDataTextColumn FieldName="Q4_Achieved" Caption="Achieved" PropertiesTextEdit-DisplayFormatString="{0} %" />
        <dx:GridViewDataTextColumn FieldName="Q4_KPIDepartmentPercentage" Caption="KPI Dept Percentage %" PropertiesTextEdit-DisplayFormatString="{0} %" />
    </Columns>
</dx:GridViewBandColumn>
        
    </Columns>
        
    <GroupSummary>
        <dx:ASPxSummaryItem FieldName="Q1_Weight" SummaryType="Sum" DisplayFormat=" {0} %"   ShowInGroupFooterColumn="Q1_Weight"/>
        <dx:ASPxSummaryItem FieldName="Q1_KPIDepartmentPercentage" SummaryType="Sum" DisplayFormat="{0} %"  ShowInGroupFooterColumn="Q1_KPIDepartmentPercentage"/>

                <dx:ASPxSummaryItem FieldName="Q2_Weight" SummaryType="Sum" DisplayFormat=" {0} %"   ShowInGroupFooterColumn="Q2_Weight"/>
        <dx:ASPxSummaryItem FieldName="Q2_KPIDepartmentPercentage" SummaryType="Sum" DisplayFormat="{0} %"  ShowInGroupFooterColumn="Q2_KPIDepartmentPercentage"/>

                <dx:ASPxSummaryItem FieldName="Q3_Weight" SummaryType="Sum" DisplayFormat=" {0} %"   ShowInGroupFooterColumn="Q3_Weight"/>
        <dx:ASPxSummaryItem FieldName="Q3_KPIDepartmentPercentage" SummaryType="Sum" DisplayFormat="{0} %"  ShowInGroupFooterColumn="Q3_KPIDepartmentPercentage"/>

                <dx:ASPxSummaryItem FieldName="Q4_Weight" SummaryType="Sum" DisplayFormat=" {0} %"   ShowInGroupFooterColumn="Q4_Weight"/>
        <dx:ASPxSummaryItem FieldName="Q4_KPIDepartmentPercentage" SummaryType="Sum" DisplayFormat="{0} %"  ShowInGroupFooterColumn="Q4_KPIDepartmentPercentage"/>

    </GroupSummary>
    <SettingsPager PageSize="20" />
       <SettingsCustomizationDialog Enabled="true" />
    <SettingsExport EnableClientSideExportAPI="true" ExcelExportMode="WYSIWYG" />
</dx:ASPxGridView>






