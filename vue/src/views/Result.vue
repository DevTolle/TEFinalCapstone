<template>
  <div>
      <h4>Your Result is: {{calculateResult}}%</h4>
      <h6>Amount of correct answers: {{$store.state.result.amountCorrect}}</h6>
      <h6>Amount of Answered questions: {{$store.state.result.amountAnswered}}</h6>

  </div>
</template>

<script>
export default {
    name: 'result',
    props: [],

    computed: {
        calculateResult(){
            let correct = this.$store.state.result.amountCorrect;
            let total = this.$store.state.result.amountAnswered;

            let average = correct/total;

            return (average.toFixed(2) * 100);
        }
    }

}

</script>

<style>

</style>